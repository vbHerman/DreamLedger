using DreamLedger.Helpers;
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
using System.Windows.Data;
using System.Windows.Input;

namespace DreamLedger.ViewModels
{
    public class ItemsViewModel : INotifyPropertyChanged
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        private readonly ICollectionView _itemsView;

        public ObservableCollection<Item> Items { get; } = new ObservableCollection<Item>();

        // 列表绑定这个视图，搜索时只刷新筛选，不重新查库
        public ICollectionView ItemsViewSource => _itemsView;

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                _itemsView?.Refresh();
                ClearSelection();   // 筛选后清空勾选，避免隐藏行继续计入合计
            }
        }

        // ---------- 多选合计 ----------
        private bool _isAllSelected;
        private bool _suppressSelectionRefresh;

        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                if (_isAllSelected == value) return;
                _isAllSelected = value;
                OnPropertyChanged();
                SetAllVisibleSelected(value);
            }
        }

        public string SelectedCountText { get; private set; } = "0";
        public string SelectedPriceSumText { get; private set; } = "0.00";
        public string SelectedMerchantPriceSumText { get; private set; } = "0.00";
        public string SelectedCbgPriceSumText { get; private set; } = "0.00";

        private Item _selectedItem;
        public Item SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();

                if (value != null)
                {
                    EditName = value.Name;
                    EditPriceText = value.Price.ToString("G");
                    EditMerchantPriceText = value.MerchantPrice.ToString("G");
                    EditCbgPriceText = value.CbgPrice.ToString("G");
                }
                else
                {
                    EditName = string.Empty;
                    EditPriceText = string.Empty;
                    EditMerchantPriceText = string.Empty;
                    EditCbgPriceText = string.Empty;
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        // ---------- 新增 ----------
        private string _newName = string.Empty;
        public string NewName
        {
            get => _newName;
            set { _newName = value; OnPropertyChanged(); }
        }

        private string _newPriceText = string.Empty;
        public string NewPriceText
        {
            get => _newPriceText;
            set { _newPriceText = value; OnPropertyChanged(); }
        }

        private string _newMerchantPriceText = string.Empty;
        public string NewMerchantPriceText
        {
            get => _newMerchantPriceText;
            set { _newMerchantPriceText = value; OnPropertyChanged(); }
        }

        private string _newCbgPriceText = string.Empty;
        public string NewCbgPriceText
        {
            get => _newCbgPriceText;
            set { _newCbgPriceText = value; OnPropertyChanged(); }
        }

        // ---------- 修改 ----------
        private string _editName = string.Empty;
        public string EditName
        {
            get => _editName;
            set { _editName = value; OnPropertyChanged(); }
        }

        private string _editPriceText = string.Empty;
        public string EditPriceText
        {
            get => _editPriceText;
            set { _editPriceText = value; OnPropertyChanged(); }
        }

        private string _editMerchantPriceText = string.Empty;
        public string EditMerchantPriceText
        {
            get => _editMerchantPriceText;
            set { _editMerchantPriceText = value; OnPropertyChanged(); }
        }

        private string _editCbgPriceText = string.Empty;
        public string EditCbgPriceText
        {
            get => _editCbgPriceText;
            set { _editCbgPriceText = value; OnPropertyChanged(); }
        }

        // ---------- 状态提示 ----------
        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            private set { _statusMessage = value; OnPropertyChanged(); }
        }

        private bool _isError;
        public bool IsError
        {
            get => _isError;
            private set { _isError = value; OnPropertyChanged(); }
        }

        // ---------- 人民币 / 梦幻币双向换算 ----------
        // 比例持久化到共享配置 ExchangeRateStore，与记账页共用同一份值。
        // 界面用本地字符串做编辑缓冲，解析成功才写回共享配置，避免每次按键回写导致光标跳动。
        private string _rmbRatioText = ExchangeRateStore.RmbRatio.ToString("G");
        public string RmbRatioText
        {
            get => _rmbRatioText;
            set
            {
                _rmbRatioText = value ?? string.Empty;
                OnPropertyChanged();
                if (double.TryParse(_rmbRatioText, out var rmb) && rmb > 0)
                    ExchangeRateStore.Update(rmb, ExchangeRateStore.CoinRatioWan);
                RecalculateRatio();
            }
        }

        private string _coinRatioText = ExchangeRateStore.CoinRatioWan.ToString("G");
        public string CoinRatioText
        {
            get => _coinRatioText;
            set
            {
                _coinRatioText = value ?? string.Empty;
                OnPropertyChanged();
                if (double.TryParse(_coinRatioText, out var coin) && coin > 0)
                    ExchangeRateStore.Update(ExchangeRateStore.RmbRatio, coin);
                RecalculateRatio();
            }
        }

        private string _dreamCoinInputText = string.Empty;
        public string DreamCoinInputText
        {
            get => _dreamCoinInputText;
            set { _dreamCoinInputText = value ?? string.Empty; OnPropertyChanged(); RecalculateRmb(); }
        }

        private string _rmbFromCoinText = string.Empty;
        public string RmbFromCoinText
        {
            get => _rmbFromCoinText;
            private set { _rmbFromCoinText = value; OnPropertyChanged(); }
        }

        private string _rmbInputText = string.Empty;
        public string RmbInputText
        {
            get => _rmbInputText;
            set { _rmbInputText = value ?? string.Empty; OnPropertyChanged(); RecalculateCoin(); }
        }

        private string _coinFromRmbText = string.Empty;
        public string CoinFromRmbText
        {
            get => _coinFromRmbText;
            private set { _coinFromRmbText = value; OnPropertyChanged(); }
        }

        private bool TryGetRatio(out double rmbRatio, out double coinRatio)
        {
            // 直接取共享配置；界面缓冲未提交合法值时仍用已保存的比例
            rmbRatio = ExchangeRateStore.RmbRatio;
            coinRatio = ExchangeRateStore.CoinRatioWan;
            return rmbRatio > 0 && coinRatio > 0;
        }

        /// <summary>人民币 = 梦幻币(万) × 人民币比例 ÷ 梦幻币比例(万)。</summary>
        private void RecalculateRmb()
        {
            if (TryGetRatio(out var rmbRatio, out var coinRatio) &&
                double.TryParse(DreamCoinInputText, out var dreamCoin))
            {
                RmbFromCoinText = (dreamCoin * rmbRatio / coinRatio).ToString("F2");
            }
            else
            {
                RmbFromCoinText = string.Empty;
            }
        }

        /// <summary>梦幻币(万) = 人民币 × 梦幻币比例(万) ÷ 人民币比例。</summary>
        private void RecalculateCoin()
        {
            if (TryGetRatio(out var rmbRatio, out var coinRatio) &&
                double.TryParse(RmbInputText, out var rmb))
            {
                CoinFromRmbText = (rmb * coinRatio / rmbRatio).ToString("F2");
            }
            else
            {
                CoinFromRmbText = string.Empty;
            }
        }

        private void RecalculateRatio()
        {
            RecalculateRmb();
            RecalculateCoin();
        }

        public ICommand AddItemCommand { get; }
        public ICommand SaveItemCommand { get; }
        public ICommand DeleteItemCommand { get; }

        public ItemsViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;

            _itemsView = CollectionViewSource.GetDefaultView(Items);
            _itemsView.Filter = obj => obj is Item item && ItemMatchesSearch(item);

            AddItemCommand = new RelayCommand(AddItem);
            SaveItemCommand = new RelayCommand(SaveItem, () => SelectedItem != null);
            DeleteItemCommand = new RelayCommand(DeleteItem, () => SelectedItem != null);
            LoadItems();

            // 记账页修改兑换比例后，同步刷新本页显示
            ExchangeRateStore.Changed += OnExchangeRateChanged;
        }

        private void OnExchangeRateChanged(object sender, EventArgs e)
        {
            _rmbRatioText = ExchangeRateStore.RmbRatio.ToString("G");
            _coinRatioText = ExchangeRateStore.CoinRatioWan.ToString("G");
            OnPropertyChanged(nameof(RmbRatioText));
            OnPropertyChanged(nameof(CoinRatioText));
            RecalculateRatio();
        }

        // 名称包含输入文字即匹配；留空显示全部
        private bool ItemMatchesSearch(Item item)
        {
            if (string.IsNullOrWhiteSpace(_searchText)) return true;
            var keyword = _searchText.Trim();
            return item.Name != null &&
                   item.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ---------- 查询 ----------
        private void LoadItems()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureItemsTable(db);

                var list = db.Items.AsNoTracking()
                                   .OrderBy(i => i.Id)
                                   .ToList();

                foreach (var oldItem in Items)
                    oldItem.PropertyChanged -= Item_PropertyChanged;

                Items.Clear();
                foreach (var item in list)
                {
                    item.PropertyChanged += Item_PropertyChanged;
                    Items.Add(item);
                }
                _itemsView?.Refresh();
                RefreshSelectionSums();
            }
            catch (Exception ex)
            {
                ShowError($"加载物品失败：{ex.Message}");
            }
        }

        // 旧数据库可能没有 Items 表或新增的列（EnsureCreated 不会补建已存在库中的缺失表/列）
        private static void EnsureItemsTable(AppDbContext db)
        {
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS ""Items"" (
                    ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Items"" PRIMARY KEY AUTOINCREMENT,
                    ""Name"" TEXT NOT NULL,
                    ""IconPath"" TEXT NOT NULL,
                    ""Price"" REAL NOT NULL,
                    ""MerchantPrice"" REAL NOT NULL DEFAULT 0,
                    ""CbgPrice"" REAL NOT NULL DEFAULT 0,
                    ""Category"" TEXT NOT NULL,
                    ""CreatedAt"" TEXT NOT NULL,
                    ""UpdatedAt"" TEXT NULL
                );");

            using var connection = new SqliteConnection(DatabaseConfig.ConnectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('Items')";

            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    columns.Add(reader.GetString(1));
            }

            foreach (var column in new[] { "MerchantPrice", "CbgPrice" })
            {
                if (!columns.Contains(column))
                {
                    command.CommandText = $@"ALTER TABLE ""Items"" ADD COLUMN ""{column}"" REAL NOT NULL DEFAULT 0";
                    command.ExecuteNonQuery();
                }
            }
        }

        // ---------- 多选合计 ----------
        private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Item.IsSelected) && !_suppressSelectionRefresh)
                RefreshSelectionSums();
        }

        private void SetAllVisibleSelected(bool selected)
        {
            var visible = _itemsView.Cast<Item>().ToList();

            _suppressSelectionRefresh = true;
            try
            {
                foreach (var item in visible)
                    item.IsSelected = selected;
            }
            finally
            {
                _suppressSelectionRefresh = false;
            }

            RefreshSelectionSums();
        }

        private void ClearSelection()
        {
            _suppressSelectionRefresh = true;
            try
            {
                foreach (var item in Items)
                    item.IsSelected = false;
            }
            finally
            {
                _suppressSelectionRefresh = false;
            }

            RefreshSelectionSums();
        }

        private void RefreshSelectionSums()
        {
            var selected = Items.Where(i => i.IsSelected).ToList();
            SelectedCountText = selected.Count.ToString();
            SelectedPriceSumText = selected.Sum(i => i.Price).ToString("F2");
            SelectedMerchantPriceSumText = selected.Sum(i => i.MerchantPrice).ToString("F2");
            SelectedCbgPriceSumText = selected.Sum(i => i.CbgPrice).ToString("F2");

            OnPropertyChanged(nameof(SelectedCountText));
            OnPropertyChanged(nameof(SelectedPriceSumText));
            OnPropertyChanged(nameof(SelectedMerchantPriceSumText));
            OnPropertyChanged(nameof(SelectedCbgPriceSumText));

            // 单项勾选变化时同步“全选”复选框状态
            var visible = _itemsView.Cast<Item>().ToList();
            var allSelected = visible.Count > 0 && visible.All(i => i.IsSelected);
            if (_isAllSelected != allSelected)
            {
                _isAllSelected = allSelected;
                OnPropertyChanged(nameof(IsAllSelected));
            }
        }

        // ---------- 新增 ----------
        private void AddItem()
        {
            var name = NewName?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowError("请输入物品名称");
                return;
            }

            if (!double.TryParse(NewPriceText?.Trim(), out var price) || price < 0)
            {
                ShowError("价格必须是非负数字");
                return;
            }

            if (!TryParseOptionalPrice(NewMerchantPriceText, out var merchantPrice))
            {
                ShowError("商人价格必须是非负数字");
                return;
            }

            if (!TryParseOptionalPrice(NewCbgPriceText, out var cbgPrice))
            {
                ShowError("CBG价格必须是非负数字");
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureItemsTable(db);

                if (NameExists(db, name))
                {
                    ShowError($"物品「{name}」已存在，名称不能重复");
                    return;
                }

                db.Items.Add(new Item
                {
                    Name = name,
                    IconPath = string.Empty,
                    Price = price,
                    MerchantPrice = merchantPrice,
                    CbgPrice = cbgPrice,
                    Category = string.Empty,
                    CreatedAt = DateTime.Now
                });
                db.SaveChanges();

                NewName = string.Empty;
                NewPriceText = string.Empty;
                NewMerchantPriceText = string.Empty;
                NewCbgPriceText = string.Empty;
                LoadItems();
                ShowInfo($"已添加「{name}」");
            }
            catch (Exception ex)
            {
                ShowError($"添加失败：{ex.Message}");
            }
        }

        // ---------- 修改 ----------
        private void SaveItem()
        {
            if (SelectedItem == null) return;

            var name = EditName?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowError("请输入物品名称");
                return;
            }

            if (!double.TryParse(EditPriceText?.Trim(), out var price) || price < 0)
            {
                ShowError("价格必须是非负数字");
                return;
            }

            if (!TryParseOptionalPrice(EditMerchantPriceText, out var merchantPrice))
            {
                ShowError("商人价格必须是非负数字");
                return;
            }

            if (!TryParseOptionalPrice(EditCbgPriceText, out var cbgPrice))
            {
                ShowError("CBG价格必须是非负数字");
                return;
            }

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureItemsTable(db);

                var item = db.Items.Find(SelectedItem.Id);
                if (item == null)
                {
                    ShowError("该物品已不存在，请重新选择");
                    LoadItems();
                    return;
                }

                if (NameExists(db, name, item.Id))
                {
                    ShowError($"物品「{name}」已存在，名称不能重复");
                    return;
                }

                item.Name = name;
                item.Price = price;
                item.MerchantPrice = merchantPrice;
                item.CbgPrice = cbgPrice;
                item.UpdatedAt = DateTime.Now;
                db.SaveChanges();

                LoadItems();
                ShowInfo($"已保存「{name}」");
            }
            catch (Exception ex)
            {
                ShowError($"保存失败：{ex.Message}");
            }
        }

        // ---------- 删除 ----------
        private void DeleteItem()
        {
            if (SelectedItem == null) return;
            var target = SelectedItem;

            var result = MessageBox.Show(
                $"确定删除物品「{target.Name}」吗？此操作不可撤销。",
                "删除确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = _dbFactory.CreateDbContext();
                EnsureItemsTable(db);

                var item = db.Items.Find(target.Id);
                if (item == null)
                {
                    ShowError("该物品已不存在");
                    LoadItems();
                    return;
                }

                db.Items.Remove(item);
                db.SaveChanges();

                LoadItems();
                ShowInfo($"已删除「{target.Name}」");
            }
            catch (DbUpdateException)
            {
                ShowError("该物品已被记账记录引用，无法删除");
            }
            catch (Exception ex)
            {
                ShowError($"删除失败：{ex.Message}");
            }
        }

        // 商人价格 / CBG价格允许留空，留空按 0 处理
        private static bool TryParseOptionalPrice(string text, out double value)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                value = 0;
                return true;
            }
            return double.TryParse(text.Trim(), out value) && value >= 0;
        }

        private static bool NameExists(AppDbContext db, string name, int? excludeId = null)
        {
            var lower = name.ToLower();
            return db.Items.Any(i =>
                i.Name.ToLower() == lower &&
                (excludeId == null || i.Id != excludeId));
        }

        private void ShowInfo(string message)
        {
            IsError = false;
            StatusMessage = message;
        }

        private void ShowError(string message)
        {
            IsError = true;
            StatusMessage = message;
        }

        // ---------- INotifyPropertyChanged ----------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
