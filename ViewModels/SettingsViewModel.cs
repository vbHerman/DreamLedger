using DreamLedger.Helpers;
using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ObservableCollection<Config> Configs { get; } = new ObservableCollection<Config>();

        private Config? _selectedConfig;
        public Config? SelectedConfig
        {
            get => _selectedConfig;
            set
            {
                _selectedConfig = value;
                OnPropertyChanged();

                if (value != null)
                {
                    ConfigKey = value.Key ?? string.Empty;
                    ConfigValue = value.Value ?? string.Empty;
                    ConfigDescription = value.Description ?? string.Empty;
                }
                else
                {
                    ClearForm();
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        private string _configKey = string.Empty;
        public string ConfigKey
        {
            get => _configKey;
            set { _configKey = value; OnPropertyChanged(); }
        }

        private string _configValue = string.Empty;
        public string ConfigValue
        {
            get => _configValue;
            set { _configValue = value; OnPropertyChanged(); }
        }

        private string _configDescription = string.Empty;
        public string ConfigDescription
        {
            get => _configDescription;
            set { _configDescription = value; OnPropertyChanged(); }
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand AddConfigCommand { get; }
        public ICommand UpdateConfigCommand { get; }
        public ICommand DeleteConfigCommand { get; }

        public SettingsViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;

            AddConfigCommand = new RelayCommand(AddConfig);
            UpdateConfigCommand = new RelayCommand(UpdateConfig, () => SelectedConfig != null);
            DeleteConfigCommand = new RelayCommand(DeleteConfig, () => SelectedConfig != null);

            // 此时 Host 已完成 EnsureCreated；为缺少 Configs 表的旧库补表
            DatabaseHelper.InitializeDatabase();

            LoadConfigs();
        }

        private void LoadConfigs()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                var list = db.Configs.AsNoTracking()
                                     .OrderBy(c => c.Id)
                                     .ToList();

                Configs.Clear();
                foreach (var config in list)
                    Configs.Add(config);
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载配置失败：{ex.Message}";
            }
        }

        private void AddConfig()
        {
            var key = ConfigKey?.Trim() ?? string.Empty;
            if (key.Length == 0)
            {
                StatusMessage = "请输入 Key";
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                if (db.Configs.Any(c => c.Key == key))
                {
                    StatusMessage = $"Key「{key}」已存在";
                    return;
                }

                db.Configs.Add(new Config
                {
                    Key = key,
                    Value = ConfigValue ?? string.Empty,
                    Description = ConfigDescription ?? string.Empty
                });
                db.SaveChanges();

                SelectedConfig = null;
                LoadConfigs();
                StatusMessage = $"已新增「{key}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"新增失败：{ex.Message}";
            }
        }

        private void UpdateConfig()
        {
            if (SelectedConfig == null) return;

            var key = ConfigKey?.Trim() ?? string.Empty;
            if (key.Length == 0)
            {
                StatusMessage = "请输入 Key";
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                var config = db.Configs.Find(SelectedConfig.Id);
                if (config == null)
                {
                    StatusMessage = "该配置已不存在，请刷新列表";
                    LoadConfigs();
                    return;
                }

                if (!string.Equals(config.Key, key, StringComparison.Ordinal) &&
                    db.Configs.Any(c => c.Key == key && c.Id != config.Id))
                {
                    StatusMessage = $"Key「{key}」已存在";
                    return;
                }

                config.Key = key;
                config.Value = ConfigValue ?? string.Empty;
                config.Description = ConfigDescription ?? string.Empty;
                db.SaveChanges();

                SelectedConfig = null;
                LoadConfigs();
                StatusMessage = $"已修改「{key}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"修改失败：{ex.Message}";
            }
        }

        private void DeleteConfig()
        {
            if (SelectedConfig == null) return;

            var target = SelectedConfig;
            var result = MessageBox.Show(
                $"确定删除配置「{target.Key}」吗？此操作不可撤销。",
                "删除确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                var config = db.Configs.Find(target.Id);
                if (config != null)
                {
                    db.Configs.Remove(config);
                    db.SaveChanges();
                }

                SelectedConfig = null;
                LoadConfigs();
                StatusMessage = $"已删除「{target.Key}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"删除失败：{ex.Message}";
            }
        }

        private void ClearForm()
        {
            ConfigKey = string.Empty;
            ConfigValue = string.Empty;
            ConfigDescription = string.Empty;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
