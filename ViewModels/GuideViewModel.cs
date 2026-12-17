using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class GuideViewModel : INotifyPropertyChanged
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ObservableCollection<Guide> Guides { get; } = new ObservableCollection<Guide>();
        public ObservableCollection<GuideCategoryNode> Categories { get; } = new ObservableCollection<GuideCategoryNode>();
        public ObservableCollection<string> CategoryOptions { get; } = new ObservableCollection<string> { "副本", "活动", "技巧", "神器攻略" };
        public ObservableCollection<string> DifficultyOptions { get; } = new ObservableCollection<string> { "简单", "困难" };

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value ?? string.Empty;
                OnPropertyChanged();
                BuildTree();
            }
        }

        private Guide _current = new Guide();
        public Guide Current
        {
            get => _current;
            set
            {
                _current = value ?? new Guide();
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand UploadImageCommand { get; }

        public GuideViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;

            AddCommand = new RelayCommand(AddGuide);
            SaveCommand = new RelayCommand(SaveGuide, () => Current.Id > 0);
            DeleteCommand = new RelayCommand(DeleteGuide, () => Current.Id > 0);
            ClearCommand = new RelayCommand(ClearForm);
            UploadImageCommand = new RelayCommand(UploadImage);

            LoadGuides();
        }

        // 供 TreeView.SelectedItemChanged 调用
        public void SelectTreeItem(object? item)
        {
            if (item is Guide guide)
            {
                Current = guide.Clone();
            }
            else if (item is GuideCategoryNode node)
            {
                Current = new Guide { Category = node.Name, UpdatedAt = DateTime.Now };
            }
        }

        private void LoadGuides()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var list = db.Guides.AsNoTracking()
                                   .OrderBy(g => g.Category)
                                   .ThenBy(g => g.Title)
                                   .ToList();

                Guides.Clear();
                foreach (var guide in list)
                    Guides.Add(guide);

                BuildTree();
                ClearForm();
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载攻略失败：{ex.Message}";
            }
        }

        private void BuildTree()
        {
            Categories.Clear();

            foreach (var category in CategoryOptions)
            {
                var node = new GuideCategoryNode { Name = category };
                foreach (var guide in Guides.Where(g => g.Category == category && MatchesSearch(g)))
                    node.Guides.Add(guide);
                Categories.Add(node);
            }
        }

        private bool MatchesSearch(Guide guide)
        {
            if (string.IsNullOrWhiteSpace(_searchText)) return true;
            var keyword = _searchText.Trim();
            return (guide.Title?.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
                   (guide.Content?.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) ?? -1) >= 0;
        }

        // EnsureCreated 不会给已有库补建新表，这里自行兼容
        private static void EnsureTable(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS ""Guides"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Guides"" PRIMARY KEY AUTOINCREMENT,
                    ""Title"" TEXT NOT NULL DEFAULT '',
                    ""Category"" TEXT NOT NULL DEFAULT '副本',
                    ""Difficulty"" TEXT NOT NULL DEFAULT '简单',
                    ""Content"" TEXT NOT NULL DEFAULT '',
                    ""ImagePath"" TEXT NOT NULL DEFAULT '',
                    ""UpdatedAt"" TEXT NOT NULL DEFAULT ''
                );");

            using var connection = new SqliteConnection(DatabaseConfig.ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('Guides')";

            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    columns.Add(reader.GetString(1));
            }

            var additions = new[]
            {
                ("Title", @"ALTER TABLE ""Guides"" ADD COLUMN ""Title"" TEXT NOT NULL DEFAULT ''"),
                ("Category", @"ALTER TABLE ""Guides"" ADD COLUMN ""Category"" TEXT NOT NULL DEFAULT '副本'"),
                ("Difficulty", @"ALTER TABLE ""Guides"" ADD COLUMN ""Difficulty"" TEXT NOT NULL DEFAULT '简单'"),
                ("Content", @"ALTER TABLE ""Guides"" ADD COLUMN ""Content"" TEXT NOT NULL DEFAULT ''"),
                ("ImagePath", @"ALTER TABLE ""Guides"" ADD COLUMN ""ImagePath"" TEXT NOT NULL DEFAULT ''"),
                ("UpdatedAt", @"ALTER TABLE ""Guides"" ADD COLUMN ""UpdatedAt"" TEXT NOT NULL DEFAULT ''")
            };

            foreach (var (name, sql) in additions)
            {
                if (!columns.Contains(name))
                {
                    command.CommandText = sql;
                    command.ExecuteNonQuery();
                }
            }
        }

        private void AddGuide()
        {
            var title = Current.Title?.Trim() ?? string.Empty;
            if (title.Length == 0)
            {
                StatusMessage = "请输入攻略标题";
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var guide = new Guide();
                guide.CopyFrom(Current);
                guide.Title = title;
                guide.UpdatedAt = DateTime.Now;

                db.Guides.Add(guide);
                db.SaveChanges();

                LoadGuides();
                StatusMessage = $"已新增攻略「{title}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"新增失败：{ex.Message}";
            }
        }

        private void SaveGuide()
        {
            if (Current.Id <= 0) return;

            var title = Current.Title?.Trim() ?? string.Empty;
            if (title.Length == 0)
            {
                StatusMessage = "请输入攻略标题";
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var guide = db.Guides.Find(Current.Id);
                if (guide == null)
                {
                    StatusMessage = "该攻略已不存在";
                    LoadGuides();
                    return;
                }

                guide.CopyFrom(Current);
                guide.Title = title;
                guide.UpdatedAt = DateTime.Now;
                db.SaveChanges();

                LoadGuides();
                StatusMessage = $"已保存攻略「{title}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"保存失败：{ex.Message}";
            }
        }

        private void DeleteGuide()
        {
            if (Current.Id <= 0) return;

            var title = Current.Title ?? string.Empty;
            var result = MessageBox.Show(
                $"确定删除攻略「{title}」吗？此操作不可撤销。",
                "删除确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var guide = db.Guides.Find(Current.Id);
                if (guide != null)
                {
                    db.Guides.Remove(guide);
                    db.SaveChanges();
                }

                LoadGuides();
                StatusMessage = $"已删除攻略「{title}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"删除失败：{ex.Message}";
            }
        }

        private void ClearForm()
        {
            Current = new Guide { UpdatedAt = DateTime.Now };
            StatusMessage = string.Empty;
        }

        private void UploadImage()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp;*.gif|所有文件|*.*"
            };
            if (dialog.ShowDialog() != true) return;

            Current.ImagePath = dialog.FileName;
            OnPropertyChanged(nameof(Current));
            StatusMessage = "已选择图片，保存攻略后生效";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
