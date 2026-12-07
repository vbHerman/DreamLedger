using DreamLedger.Helpers;                  // 引用 DatabaseHelper
using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;              // 用于 DispatcherTimer

namespace DreamLedger.ViewModels
{
    public class RecordViewModel : INotifyPropertyChanged
    {
        // ---------- 物品模糊查询 ----------
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        private readonly ObservableCollection<Item> _items = new ObservableCollection<Item>();
        public ICollectionView ItemViewSource { get; }

        // 供独立物品选择器使用
        public IReadOnlyList<Item> AvailableItems => _items.ToList();

        private string _itemSearchText = string.Empty;
        public string ItemSearchText
        {
            get => _itemSearchText;
            set
            {
                _itemSearchText = value ?? string.Empty;
                OnPropertyChanged();
                ItemViewSource?.Refresh();

                // 用户继续输入时不再沿用旧选中项，避免误记其他物品
                if (_selectedItem != null &&
                    !string.Equals(_itemSearchText, _selectedItem.Name, StringComparison.OrdinalIgnoreCase))
                {
                    _selectedItem = null;
                    OnPropertyChanged(nameof(SelectedItem));
                }
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private Item? _selectedItem;
        public Item? SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedItemName));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string SelectedItemName => SelectedItem?.Name ?? string.Empty;

        // ---------- 记账相关 ----------
        private ObservableCollection<GainRecord> _gainRecords;
        public ObservableCollection<GainRecord> GainRecords
        {
            get => _gainRecords;
            set { _gainRecords = value; OnPropertyChanged(); }
        }

        public double TotalGain => GainRecords?.Sum(r => r.CashAmount) ?? 0;

        // 暂停时结算的消耗现金；今日净收益 = 今日总收益 - 结算消耗，可为负数
        private double _settledCashConsumed;
        public double NetGain => TotalGain - _settledCashConsumed;

        // 手动金额录入：名称固定写“金额”
        private string _amountText = string.Empty;
        public string AmountText
        {
            get => _amountText;
            set { _amountText = value; OnPropertyChanged(); CommandManager.InvalidateRequerySuggested(); }
        }

        public ICommand RecordItemCommand { get; }
        public ICommand SaveAmountCommand { get; }
        public ICommand OpenItemSelectorCommand { get; }

        // ---------- 计时器相关 ----------
        private DispatcherTimer _timer;
        private DateTime _startTime;
        private TimeSpan _elapsedTime;
        private bool _isRunning;

        // 当前累计时间（显示用）
        public string ElapsedTimeDisplay => _elapsedTime.ToString(@"hh\:mm\:ss");

        // 当前已消耗点数（累计）
        private double _totalPointsConsumed;
        public double TotalPointsConsumed
        {
            get => _totalPointsConsumed;
            private set { _totalPointsConsumed = value; OnPropertyChanged(); }
        }

        // 当前已消耗现金（累计）
        private double _totalCashConsumed;
        public double TotalCashConsumed
        {
            get => _totalCashConsumed;
            private set { _totalCashConsumed = value; OnPropertyChanged(); }
        }

        // 点卡单价（每点对应现金）
        private double _pointCardPrice;
        public double PointCardPrice
        {
            get => _pointCardPrice;
            set { _pointCardPrice = value; OnPropertyChanged(); }
        }

        // 消耗倍率：1 倍或 5 倍（用于多账号同时在线）
        private int _consumptionMultiplier = 1;
        public int ConsumptionMultiplier
        {
            get => _consumptionMultiplier;
            private set
            {
                if (_consumptionMultiplier == value) return;
                _consumptionMultiplier = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ConsumptionMultiplierText));
                OnPropertyChanged(nameof(FiveTimesButtonText));
                RecalculateConsumption();
            }
        }

        public string ConsumptionMultiplierText => ConsumptionMultiplier == 5 ? "5倍" : "1倍";
        public string FiveTimesButtonText => ConsumptionMultiplier == 5 ? "恢复1倍" : "5倍消耗";

        // 控制命令
        public ICommand StartTimerCommand { get; }
        public ICommand PauseTimerCommand { get; }
        public ICommand ResetTimerCommand { get; }
        public ICommand ToggleConsumptionMultiplierCommand { get; }

        // ---------- 构造函数 ----------
        public RecordViewModel(IDbContextFactory<AppDbContext> dbFactory)
        {
            _dbFactory = dbFactory;

            ItemViewSource = CollectionViewSource.GetDefaultView(_items);
            ItemViewSource.Filter = obj => obj is Item item && ItemMatchesSearch(item);
            LoadItems();

            // 加载点卡单价（从数据库）
            LoadPointCardPrice();

            GainRecords = new ObservableCollection<GainRecord>();
            RecordItemCommand = new RelayCommand(RecordItem, () => SelectedItem != null);
            SaveAmountCommand = new RelayCommand(SaveAmount,
                () => double.TryParse(AmountText?.Trim(), out var amount) && amount > 0);
            OpenItemSelectorCommand = new RelayCommand(OpenItemSelector);

            // 初始化计时器
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1); // 每秒更新一次
            _timer.Tick += Timer_Tick;

            // 初始化命令
            StartTimerCommand = new RelayCommand(StartTimer);
            PauseTimerCommand = new RelayCommand(PauseTimer);
            ResetTimerCommand = new RelayCommand(ResetTimer);
            ToggleConsumptionMultiplierCommand = new RelayCommand(ToggleConsumptionMultiplier);

            // 初始显示清零
            ResetTimer();

            // 物品库页修改兑换比例后，同步刷新本页显示与计算
            ExchangeRateStore.Changed += OnExchangeRateChanged;
        }

        private void OnExchangeRateChanged(object sender, EventArgs e)
        {
            OnPropertyChanged(nameof(RatioRmb));
            OnPropertyChanged(nameof(RatioCoinWan));
            Recalculate();
        }

        // ---------- 物品模糊查询 ----------
        private void LoadItems()
        {
            try
            {
                using var db = _dbFactory.CreateDbContext();
                var list = db.Items.AsNoTracking()
                                   .OrderBy(i => i.Name)
                                   .ToList();

                _items.Clear();
                foreach (var item in list)
                    _items.Add(item);
                ItemViewSource.Refresh();
            }
            catch (Exception)
            {
                // 物品表可能尚未建立；保持空列表即可
                _items.Clear();
                ItemViewSource.Refresh();
            }
        }

        private bool ItemMatchesSearch(Item item)
        {
            if (string.IsNullOrWhiteSpace(_itemSearchText)) return true;
            var keyword = _itemSearchText.Trim();
            return item.Name != null &&
                   item.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ---------- 数据库加载配置 ----------
        private void LoadPointCardPrice()
        {
            string priceStr = DatabaseHelper.GetConfigValue("PointCardPrice");
            if (double.TryParse(priceStr, out double price))
                PointCardPrice = price;
            else
                PointCardPrice = 1.43; // 默认值
        }

        // 保存配置（可在设置页面调用）
        public void SavePointCardPrice(double newPrice)
        {
            PointCardPrice = newPrice;
            DatabaseHelper.SetConfigValue("PointCardPrice", newPrice.ToString());
        }

        // ---------- 计时器逻辑 ----------
        private void Timer_Tick(object sender, EventArgs e)
        {
            // 计算已用时间
            _elapsedTime = DateTime.Now - _startTime;
            OnPropertyChanged(nameof(ElapsedTimeDisplay));

            RecalculateConsumption();
        }

        // 按当前倍率重算消耗点数与现金
        private void RecalculateConsumption()
        {
            // 计算消耗点数：每分钟0.1点，换算成秒就是 0.1/60 点/秒
            double pointsPerSecond = 0.1 / 60.0;
            TotalPointsConsumed = _elapsedTime.TotalSeconds * pointsPerSecond * ConsumptionMultiplier;

            // 计算消耗现金 = 点数 × 单价
            TotalCashConsumed = TotalPointsConsumed * PointCardPrice;
        }

        private void ToggleConsumptionMultiplier()
        {
            ConsumptionMultiplier = ConsumptionMultiplier == 1 ? 5 : 1;
        }

        private void StartTimer()
        {
            if (_isRunning) return;
            _startTime = DateTime.Now - _elapsedTime; // 保留已累计时间
            StartTimeText = DateTime.Now.ToString("HH:mm");
            _isRunning = true;
            _timer.Start();
        }

        private void PauseTimer()
        {
            if (!_isRunning) return;
            _isRunning = false;
            _timer.Stop();

            EndTimeText = DateTime.Now.ToString("HH:mm");

            // 暂停时把当前消耗固定下来，用于计算今日净收益
            _settledCashConsumed = TotalCashConsumed;
            OnPropertyChanged(nameof(NetGain));
        }

        private void ResetTimer()
        {
            _timer.Stop();
            _isRunning = false;
            _elapsedTime = TimeSpan.Zero;
            TotalPointsConsumed = 0;
            TotalCashConsumed = 0;
            _settledCashConsumed = 0;
            OnPropertyChanged(nameof(ElapsedTimeDisplay));
            OnPropertyChanged(nameof(NetGain));
        }

        // 是否允许开始/暂停（可根据需要添加CanExecute，此处简化）
        private bool CanStart() => !_isRunning;
        private bool CanPause() => _isRunning;

        // ---------- 记账方法 ----------
        private void OpenItemSelector()
        {
            var selector = new ItemSelectorView(AvailableItems);
            if (selector.ShowDialog() == true && selector.SelectedItem != null)
                SelectedItem = selector.SelectedItem;
        }

        // 选中物品后，按商人价记录一条收益
        private void RecordItem()
        {
            if (SelectedItem == null) return;
            AddGainRecord(SelectedItem.Name, SelectedItem.MerchantPrice);
        }

        // 手动录入金额，名称固定写“金额”
        private void SaveAmount()
        {
            var text = AmountText?.Trim() ?? string.Empty;
            if (!double.TryParse(text, out var amount) || amount <= 0) return;

            AddGainRecord("金额", amount);
            AmountText = string.Empty;
        }

        private void AddGainRecord(string name, double amount)
        {
            if (string.IsNullOrWhiteSpace(name)) return;

            GainRecords.Add(new GainRecord(name, amount));
            OnPropertyChanged(nameof(TotalGain));
            OnPropertyChanged(nameof(NetGain));
        }

        // ---------- 收益计算 ----------
        private string _startTimeText = string.Empty;
        public string StartTimeText
        {
            get => _startTimeText;
            set { _startTimeText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
        }

        private string _endTimeText = string.Empty;
        public string EndTimeText
        {
            get => _endTimeText;
            set { _endTimeText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
        }

        private int _accountCount = 5;
        public int AccountCount
        {
            get => _accountCount;
            set { _accountCount = value; OnPropertyChanged(); Recalculate(); }
        }

        // 用可空类型让空字符串显示为空白；5 个临时输入框的合计会写到这里
        private double? _coinIncomeWan;
        public double? CoinIncomeWan
        {
            get => _coinIncomeWan;
            set { _coinIncomeWan = value; OnPropertyChanged(); Recalculate(); }
        }

        // 右侧 5 个临时输入框：仅存在于内存，不绑定表或字段
        private string _extraIncome1Text = string.Empty;
        public string ExtraIncome1Text
        {
            get => _extraIncome1Text;
            set { _extraIncome1Text = value ?? string.Empty; OnPropertyChanged(); UpdateCoinIncomeFromExtras(); }
        }

        private string _extraIncome2Text = string.Empty;
        public string ExtraIncome2Text
        {
            get => _extraIncome2Text;
            set { _extraIncome2Text = value ?? string.Empty; OnPropertyChanged(); UpdateCoinIncomeFromExtras(); }
        }

        private string _extraIncome3Text = string.Empty;
        public string ExtraIncome3Text
        {
            get => _extraIncome3Text;
            set { _extraIncome3Text = value ?? string.Empty; OnPropertyChanged(); UpdateCoinIncomeFromExtras(); }
        }

        private string _extraIncome4Text = string.Empty;
        public string ExtraIncome4Text
        {
            get => _extraIncome4Text;
            set { _extraIncome4Text = value ?? string.Empty; OnPropertyChanged(); UpdateCoinIncomeFromExtras(); }
        }

        private string _extraIncome5Text = string.Empty;
        public string ExtraIncome5Text
        {
            get => _extraIncome5Text;
            set { _extraIncome5Text = value ?? string.Empty; OnPropertyChanged(); UpdateCoinIncomeFromExtras(); }
        }

        private void UpdateCoinIncomeFromExtras()
        {
            var values = new[]
            {
                ExtraIncome1Text, ExtraIncome2Text, ExtraIncome3Text,
                ExtraIncome4Text, ExtraIncome5Text
            };

            double sum = 0;
            var hasValue = false;
            foreach (var text in values)
            {
                if (double.TryParse(text?.Trim(), out var value))
                {
                    sum += value;
                    hasValue = true;
                }
            }

            CoinIncomeWan = hasValue ? sum : null;
        }

        // 比例人民币 / 比例游戏币（万）：读写共享配置 ExchangeRateStore，与物品库页共用同一份值
        public double RatioRmb
        {
            get => ExchangeRateStore.RmbRatio;
            set
            {
                if (value <= 0 || Math.Abs(value - ExchangeRateStore.RmbRatio) < 1e-9) return;
                ExchangeRateStore.Update(value, ExchangeRateStore.CoinRatioWan);
                OnPropertyChanged();
                Recalculate();
            }
        }

        public double RatioCoinWan
        {
            get => ExchangeRateStore.CoinRatioWan;
            set
            {
                if (value <= 0 || Math.Abs(value - ExchangeRateStore.CoinRatioWan) < 1e-9) return;
                ExchangeRateStore.Update(ExchangeRateStore.RmbRatio, value);
                OnPropertyChanged();
                Recalculate();
            }
        }

        private double _pointsPerHour = 6;
        public double PointsPerHour
        {
            get => _pointsPerHour;
            set { _pointsPerHour = value; OnPropertyChanged(); Recalculate(); }
        }

        private double _rmbPerPoint = 0.1;
        public double RmbPerPoint
        {
            get => _rmbPerPoint;
            set { _rmbPerPoint = value; OnPropertyChanged(); Recalculate(); }
        }

        // 在线小时 = 结束时间 - 开始时间（跨天自动 +24 小时）
        public double OnlineHours
        {
            get
            {
                if (!TimeSpan.TryParse(StartTimeText, out var start) ||
                    !TimeSpan.TryParse(EndTimeText, out var end))
                    return 0;

                var span = end - start;
                if (span < TimeSpan.Zero)
                    span += TimeSpan.FromDays(1);
                return span.TotalHours;
            }
        }

        // 总点卡 = 在线小时 × 每小时点数 × 账号数量
        public double TotalPoints => OnlineHours * PointsPerHour * AccountCount;

        // 点卡人民币 = 总点卡 × 每点人民币
        public double PointCardRmb => TotalPoints * RmbPerPoint;

        // 收益人民币 = 游戏币收益（万）× 比例人民币 / 比例游戏币（万）
        public double IncomeRmb => RatioCoinWan > 0 ? (CoinIncomeWan ?? 0) * RatioRmb / RatioCoinWan : 0;

        // 净收益 = 收益人民币 - 点卡人民币
        public double NetRmb => IncomeRmb - PointCardRmb;

        private void Recalculate()
        {
            OnPropertyChanged(nameof(OnlineHours));
            OnPropertyChanged(nameof(TotalPoints));
            OnPropertyChanged(nameof(PointCardRmb));
            OnPropertyChanged(nameof(IncomeRmb));
            OnPropertyChanged(nameof(NetRmb));
        }

        // ---------- INotifyPropertyChanged ----------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}