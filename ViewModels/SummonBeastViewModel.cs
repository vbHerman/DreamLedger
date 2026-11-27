using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class SummonBeastViewModel : INotifyPropertyChanged
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ObservableCollection<SummonBeast> Beasts { get; } = new ObservableCollection<SummonBeast>();

        // 表单直接绑定到这个对象；选中列表项时复制一份，避免改到未保存的数据
        private SummonBeast _current = new SummonBeast();
        public SummonBeast Current
        {
            get => _current;
            set
            {
                _current = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private SummonBeast _selectedBeast;
        public SummonBeast SelectedBeast
        {
            get => _selectedBeast;
            set
            {
                _selectedBeast = value;
                OnPropertyChanged();
                Current = value != null ? value.Clone() : new SummonBeast();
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
        public ICommand CalculateCommand { get; }
        public ICommand ClearCommand { get; }

        public SummonBeastViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
            AddCommand = new RelayCommand(AddBeast);
            SaveCommand = new RelayCommand(SaveBeast, () => SelectedBeast != null);
            DeleteCommand = new RelayCommand(DeleteBeast, () => SelectedBeast != null);
            CalculateCommand = new RelayCommand(Calculate);
            ClearCommand = new RelayCommand(Clear);
            LoadBeasts();
        }

        // ---------- 查询 ----------
        private void LoadBeasts()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var list = db.SummonBeasts.AsNoTracking()
                                          .OrderBy(b => b.Id)
                                          .ToList();

                Beasts.Clear();
                foreach (var beast in list)
                    Beasts.Add(beast);
            }
            catch (Exception ex)
            {
                ShowError($"加载召唤兽失败：{ex.Message}");
            }
        }

        // 旧库可能没有 SummonBeasts 表（EnsureCreated 不会给已有库补建新表）
        private static void EnsureTable(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS ""SummonBeasts"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_SummonBeasts"" PRIMARY KEY AUTOINCREMENT,
                    ""Name"" TEXT NOT NULL DEFAULT '',
                    ""Level"" INTEGER NOT NULL,
                    ""Growth"" REAL NOT NULL,
                    ""AttackAptitude"" REAL NOT NULL,
                    ""SpeedAptitude"" REAL NOT NULL,
                    ""HpAptitude"" REAL NOT NULL,
                    ""Bracer"" REAL NOT NULL,
                    ""NecklaceDamage"" REAL NOT NULL,
                    ""NecklaceSpeed"" REAL NOT NULL,
                    ""ArmorDamage"" REAL NOT NULL,
                    ""ArmorHp"" REAL NOT NULL,
                    ""Strength"" REAL NOT NULL,
                    ""Agility"" REAL NOT NULL,
                    ""Stamina"" REAL NOT NULL,
                    ""Attack"" REAL NOT NULL,
                    ""Speed"" REAL NOT NULL,
                    ""Hp"" REAL NOT NULL,
                    ""Swift"" REAL NOT NULL,
                    ""Robust"" REAL NOT NULL,
                    ""MountDamage"" REAL NOT NULL,
                    ""MountSpeed"" REAL NOT NULL,
                    ""MountHp"" REAL NOT NULL DEFAULT 0,
                    ""Jingyue"" REAL NOT NULL
                );");

            // 兼容早期用「参数1/参数2」命名的旧表，直接重命名列并保留数据
            using var connection = new SqliteConnection(DatabaseConfig.ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('SummonBeasts')";

            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    columns.Add(reader.GetString(1));
            }

            var renames = new (string Old, string New)[]
            {
                ("NecklaceParam1", "NecklaceDamage"),
                ("NecklaceParam2", "NecklaceSpeed"),
                ("ArmorParam1", "ArmorDamage"),
                ("ArmorParam2", "ArmorHp"),
                ("MountParam1", "MountDamage"),
                ("MountParam2", "MountSpeed"),
            };

            foreach (var (oldName, newName) in renames)
            {
                if (columns.Contains(oldName) && !columns.Contains(newName))
                {
                    command.CommandText = $@"ALTER TABLE ""SummonBeasts"" RENAME COLUMN ""{oldName}"" TO ""{newName}""";
                    command.ExecuteNonQuery();
                }
            }

            // 旧表缺少 Name 列时补上
            if (!columns.Contains("Name"))
            {
                command.CommandText = @"ALTER TABLE ""SummonBeasts"" ADD COLUMN ""Name"" TEXT NOT NULL DEFAULT ''";
                command.ExecuteNonQuery();
            }

            // 旧表缺少 MountHp 列时补上
            if (!columns.Contains("MountHp"))
            {
                command.CommandText = @"ALTER TABLE ""SummonBeasts"" ADD COLUMN ""MountHp"" REAL NOT NULL DEFAULT 0";
                command.ExecuteNonQuery();
            }
        }

        // ---------- 计算属性 ----------
        private void Calculate()
        {
            if (Current == null) return;
            Current.CalculateStats();
            OnPropertyChanged(nameof(Current));   // 实体未实现 INPC，通知界面刷新计算结果
        }

        // ---------- 清空表单 ----------
        private void Clear()
        {
            SelectedBeast = null;
            Current = new SummonBeast();
            StatusMessage = string.Empty;
            CommandManager.InvalidateRequerySuggested();
        }

        // ---------- 新增 ----------
        private void AddBeast()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var beast = new SummonBeast();
                beast.CopyFrom(Current);
                beast.NormalizeNullsToZero();

                db.SummonBeasts.Add(beast);
                db.SaveChanges();

                SelectedBeast = null;
                LoadBeasts();
                ShowInfo("已添加召唤兽");
            }
            catch (Exception ex)
            {
                ShowError($"添加失败：{ex.Message}");
            }
        }

        // ---------- 修改 ----------
        private void SaveBeast()
        {
            if (SelectedBeast == null || Current == null || Current.Id <= 0)
            {
                ShowError("请先在列表中选中要修改的召唤兽");
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var beast = db.SummonBeasts.Find(Current.Id);
                if (beast == null)
                {
                    ShowError("该召唤兽已不存在");
                    SelectedBeast = null;
                    LoadBeasts();
                    return;
                }

                beast.CopyFrom(Current);
                beast.NormalizeNullsToZero();

                db.SaveChanges();

                LoadBeasts();
                ShowInfo("已保存修改");
            }
            catch (Exception ex)
            {
                ShowError($"保存失败：{ex.Message}");
            }
        }

        // ---------- 删除 ----------
        private void DeleteBeast()
        {
            if (SelectedBeast == null) return;
            var target = SelectedBeast;

            var result = MessageBox.Show(
                $"确定删除该召唤兽（编号 {target.Id}）吗？此操作不可撤销。",
                "删除确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var beast = db.SummonBeasts.Find(target.Id);
                if (beast != null)
                {
                    db.SummonBeasts.Remove(beast);
                    db.SaveChanges();
                }

                SelectedBeast = null;
                LoadBeasts();
                ShowInfo("已删除召唤兽");
            }
            catch (Exception ex)
            {
                ShowError($"删除失败：{ex.Message}");
            }
        }

        private void ShowError(string message) => StatusMessage = message;

        private void ShowInfo(string message) => StatusMessage = message;

        // ---------- INotifyPropertyChanged ----------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
