using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class EquipmentLoadoutViewModel : INotifyPropertyChanged
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;

        public ObservableCollection<EquipmentLoadout> Loadouts { get; } = new ObservableCollection<EquipmentLoadout>();

        private EquipmentLoadout _current = new EquipmentLoadout();
        public EquipmentLoadout Current
        {
            get => _current;
            set
            {
                _current = value ?? new EquipmentLoadout();
                _selectedRace = _current.Race ?? "人族";
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedRace));
                RefreshSummary();
            }
        }

        public ObservableCollection<string> Races { get; } = new ObservableCollection<string>
        {
            "人族", "魔族", "仙族"
        };

        private string _selectedRace = "人族";
        public string SelectedRace
        {
            get => _selectedRace;
            set
            {
                _selectedRace = value ?? "人族";
                Current.Race = _selectedRace;
                OnPropertyChanged();
                RefreshSummary();
            }
        }

        private EquipmentLoadout? _selectedLoadout;
        public EquipmentLoadout? SelectedLoadout
        {
            get => _selectedLoadout;
            set
            {
                _selectedLoadout = value;
                OnPropertyChanged();
                Current = value != null ? value.Clone() : new EquipmentLoadout();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public double CurrentTotalPrice { get; private set; }
        public double CurrentTotalSpeed { get; private set; }
        public double CurrentTotalDefense { get; private set; }
        public double CurrentWeaponMagicDamage { get; private set; }
        public double CurrentWeaponTotalDamage { get; private set; }
        public double CurrentStrengthToDamageRatio { get; private set; }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshSummaryCommand { get; }

        public EquipmentLoadoutViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;

            AddCommand = new RelayCommand(AddLoadout);
            SaveCommand = new RelayCommand(SaveLoadout, () => SelectedLoadout != null);
            DeleteCommand = new RelayCommand(DeleteLoadout, () => SelectedLoadout != null);
            RefreshSummaryCommand = new RelayCommand(RefreshSummary);

            LoadLoadouts();
        }

        private void LoadLoadouts()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var list = db.EquipmentLoadouts.AsNoTracking()
                                              .OrderBy(l => l.Id)
                                              .ToList();

                Loadouts.Clear();
                foreach (var loadout in list)
                    Loadouts.Add(loadout);

                SelectedLoadout = null;
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载配装方案失败：{ex.Message}";
            }
        }

        // EnsureCreated 不会给已有库补建新表，这里自行兼容
        private static void EnsureTable(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS ""EquipmentLoadouts"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_EquipmentLoadouts"" PRIMARY KEY AUTOINCREMENT,
                    ""Name"" TEXT NOT NULL DEFAULT '默认配装',
                    ""Race"" TEXT NOT NULL DEFAULT '人族',
                    ""BaseDamage"" REAL NOT NULL DEFAULT 0,
                    ""BaseMagicDamage"" REAL NOT NULL DEFAULT 0,
                    ""BaseSpeed"" REAL NOT NULL DEFAULT 0,
                    ""BaseDefense"" REAL NOT NULL DEFAULT 0,
                    ""BaseHp"" REAL NOT NULL DEFAULT 0,
                    ""BaseMagicDefense"" REAL NOT NULL DEFAULT 0,
                    ""Helmet_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Helmet_Hit"" REAL NOT NULL DEFAULT 0,
                    ""Helmet_Price"" REAL NOT NULL DEFAULT 0,
                    ""Belt_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Belt_Hp"" REAL NOT NULL DEFAULT 0,
                    ""Belt_Speed"" REAL NOT NULL DEFAULT 0,
                    ""Belt_Price"" REAL NOT NULL DEFAULT 0,
                    ""Shoes_Agility"" REAL NOT NULL DEFAULT 0,
                    ""Shoes_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Shoes_Speed"" REAL NOT NULL DEFAULT 0,
                    ""Shoes_Price"" REAL NOT NULL DEFAULT 0,
                    ""Clothes_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Clothes_Strength"" REAL NOT NULL DEFAULT 0,
                    ""Clothes_Agility"" REAL NOT NULL DEFAULT 0,
                    ""Clothes_Magic"" REAL NOT NULL DEFAULT 0,
                    ""Clothes_Price"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Damage"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Hit"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Agility"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Strength"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Magic"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Endurance"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Constitution"" REAL NOT NULL DEFAULT 0,
                    ""Weapon_Price"" REAL NOT NULL DEFAULT 0,
                    ""Necklace_Spirit"" REAL NOT NULL DEFAULT 0,
                    ""Necklace_Price"" REAL NOT NULL DEFAULT 0,
                    ""Earring_MagDmg"" REAL NOT NULL DEFAULT 0,
                    ""Earring_Speed"" REAL NOT NULL DEFAULT 0,
                    ""Earring_PhyDmg"" REAL NOT NULL DEFAULT 0,
                    ""Earring_Price"" REAL NOT NULL DEFAULT 0,
                    ""Ring_MagDmg"" REAL NOT NULL DEFAULT 0,
                    ""Ring_Speed"" REAL NOT NULL DEFAULT 0,
                    ""Ring_PhyDmg"" REAL NOT NULL DEFAULT 0,
                    ""Ring_Price"" REAL NOT NULL DEFAULT 0,
                    ""Accessory_Hp"" REAL NOT NULL DEFAULT 0,
                    ""Accessory_MagDef"" REAL NOT NULL DEFAULT 0,
                    ""Accessory_Speed"" REAL NOT NULL DEFAULT 0,
                    ""Accessory_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Accessory_Price"" REAL NOT NULL DEFAULT 0,
                    ""Bracelet_Hp"" REAL NOT NULL DEFAULT 0,
                    ""Bracelet_MagDef"" REAL NOT NULL DEFAULT 0,
                    ""Bracelet_Defense"" REAL NOT NULL DEFAULT 0,
                    ""Bracelet_Price"" REAL NOT NULL DEFAULT 0,
                    ""YangPo_Speed"" REAL NOT NULL DEFAULT 0,
                    ""YangPo_MagDmg"" REAL NOT NULL DEFAULT 0,
                    ""YangPo_PhyDmg"" REAL NOT NULL DEFAULT 0,
                    ""YangPo_Price"" REAL NOT NULL DEFAULT 0,
                    ""YinPo_Hp"" REAL NOT NULL DEFAULT 0,
                    ""YinPo_Defense"" REAL NOT NULL DEFAULT 0,
                    ""YinPo_MagDef"" REAL NOT NULL DEFAULT 0,
                    ""YinPo_Price"" REAL NOT NULL DEFAULT 0
                );");

            using var connection = new SqliteConnection(DatabaseConfig.ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('EquipmentLoadouts')";

            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    columns.Add(reader.GetString(1));
            }

            if (!columns.Contains("Name"))
            {
                command.CommandText = @"ALTER TABLE ""EquipmentLoadouts"" ADD COLUMN ""Name"" TEXT NOT NULL DEFAULT '默认配装'";
                command.ExecuteNonQuery();
            }

            if (!columns.Contains("Race"))
            {
                command.CommandText = @"ALTER TABLE ""EquipmentLoadouts"" ADD COLUMN ""Race"" TEXT NOT NULL DEFAULT '人族'";
                command.ExecuteNonQuery();
            }

            var realColumns = new[]
            {
                "BaseDamage", "BaseMagicDamage", "BaseSpeed", "BaseDefense", "BaseHp", "BaseMagicDefense",
                "Helmet_Defense", "Helmet_Hit", "Helmet_Price",
                "Belt_Defense", "Belt_Hp", "Belt_Speed", "Belt_Price",
                "Shoes_Agility", "Shoes_Defense", "Shoes_Speed", "Shoes_Price",
                "Clothes_Defense", "Clothes_Strength", "Clothes_Agility", "Clothes_Magic", "Clothes_Price",
                "Weapon_Damage", "Weapon_Hit", "Weapon_Agility", "Weapon_Strength", "Weapon_Magic",
                "Weapon_Endurance", "Weapon_Constitution", "Weapon_Price",
                "Necklace_Spirit", "Necklace_Price",
                "Earring_MagDmg", "Earring_Speed", "Earring_PhyDmg", "Earring_Price",
                "Ring_MagDmg", "Ring_Speed", "Ring_PhyDmg", "Ring_Price",
                "Accessory_Hp", "Accessory_MagDef", "Accessory_Speed", "Accessory_Defense", "Accessory_Price",
                "Bracelet_Hp", "Bracelet_MagDef", "Bracelet_Defense", "Bracelet_Price",
                "YangPo_Speed", "YangPo_MagDmg", "YangPo_PhyDmg", "YangPo_Price",
                "YinPo_Hp", "YinPo_Defense", "YinPo_MagDef", "YinPo_Price"
            };

            foreach (var column in realColumns)
            {
                if (!columns.Contains(column))
                {
                    command.CommandText = $@"ALTER TABLE ""EquipmentLoadouts"" ADD COLUMN ""{column}"" REAL NOT NULL DEFAULT 0";
                    command.ExecuteNonQuery();
                }
            }
        }

        private void AddLoadout()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var loadout = new EquipmentLoadout();
                loadout.CopyFrom(Current);
                if (string.IsNullOrWhiteSpace(loadout.Name))
                    loadout.Name = "默认配装";

                db.EquipmentLoadouts.Add(loadout);
                db.SaveChanges();

                LoadLoadouts();
                StatusMessage = $"已添加配装方案「{loadout.Name}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"添加失败：{ex.Message}";
            }
        }

        private void SaveLoadout()
        {
            if (SelectedLoadout == null) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var loadout = db.EquipmentLoadouts.Find(SelectedLoadout.Id);
                if (loadout == null)
                {
                    StatusMessage = "该配装方案已不存在";
                    LoadLoadouts();
                    return;
                }

                loadout.CopyFrom(Current);
                if (string.IsNullOrWhiteSpace(loadout.Name))
                    loadout.Name = "默认配装";

                db.SaveChanges();

                LoadLoadouts();
                StatusMessage = $"已保存配装方案「{loadout.Name}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"保存失败：{ex.Message}";
            }
        }

        private void DeleteLoadout()
        {
            if (SelectedLoadout == null) return;

            var target = SelectedLoadout;
            var result = MessageBox.Show(
                $"确定删除配装方案「{target.Name}」吗？此操作不可撤销。",
                "删除确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureTable(db);

                var loadout = db.EquipmentLoadouts.Find(target.Id);
                if (loadout != null)
                {
                    db.EquipmentLoadouts.Remove(loadout);
                    db.SaveChanges();
                }

                LoadLoadouts();
                StatusMessage = $"已删除配装方案「{target.Name}」";
            }
            catch (Exception ex)
            {
                StatusMessage = $"删除失败：{ex.Message}";
            }
        }

        // 供页面输入框失去焦点时调用，刷新汇总显示
        public void RefreshSummary()
        {
            CurrentTotalPrice = Current?.TotalPrice ?? 0;
            CurrentTotalSpeed = Current?.TotalSpeed ?? 0;
            CurrentTotalDefense = Current?.TotalDefense ?? 0;
            CurrentWeaponMagicDamage = Current?.WeaponMagicDamage ?? 0;
            CurrentWeaponTotalDamage = Current?.WeaponTotalDamage ?? 0;
            CurrentStrengthToDamageRatio = Current?.StrengthToDamageRatio ?? 0.67;

            OnPropertyChanged(nameof(CurrentTotalPrice));
            OnPropertyChanged(nameof(CurrentTotalSpeed));
            OnPropertyChanged(nameof(CurrentTotalDefense));
            OnPropertyChanged(nameof(CurrentWeaponMagicDamage));
            OnPropertyChanged(nameof(CurrentWeaponTotalDamage));
            OnPropertyChanged(nameof(CurrentStrengthToDamageRatio));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
