using DreamLedger.Helpers;                  // 引用 DatabaseHelper
using DreamLedger.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;              // 用于 DispatcherTimer

namespace DreamLedger.ViewModels
{
    public class RecordViewModel : INotifyPropertyChanged
    {
        // ---------- 下拉数据源 ----------
        public List<string> ItemNames { get; set; }

        // ---------- 记账相关 ----------
        private ObservableCollection<GainRecord> _gainRecords;
        public ObservableCollection<GainRecord> GainRecords
        {
            get => _gainRecords;
            set { _gainRecords = value; OnPropertyChanged(); }
        }

        private string _itemName;
        public string ItemName
        {
            get => _itemName;
            set { _itemName = value; OnPropertyChanged(); }
        }

        private int _cashAmount;
        public int CashAmount
        {
            get => _cashAmount;
            set { _cashAmount = value; OnPropertyChanged(); }
        }

        public int TotalGain => GainRecords?.Sum(r => r.CashAmount) ?? 0;

        public ICommand AddGainRecordCommand { get; }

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

        // 控制命令
        public ICommand StartTimerCommand { get; }
        public ICommand PauseTimerCommand { get; }
        public ICommand ResetTimerCommand { get; }

        // ---------- 构造函数 ----------
        public RecordViewModel()
        {
            // 加载点卡单价（从数据库）
            LoadPointCardPrice();

            // 初始化下拉数据
            ItemNames = new List<string> { "物品1", "物品2", "物品3" };

            GainRecords = new ObservableCollection<GainRecord>();
            AddGainRecordCommand = new RelayCommand(AddGainRecord, CanAddGainRecord);

            // 初始化计时器
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1); // 每秒更新一次
            _timer.Tick += Timer_Tick;

            // 初始化命令
            StartTimerCommand = new RelayCommand(StartTimer);
            PauseTimerCommand = new RelayCommand(PauseTimer);
            ResetTimerCommand = new RelayCommand(ResetTimer);

            // 初始显示清零
            ResetTimer();
        }

        // ---------- 数据库加载配置 ----------
        private void LoadPointCardPrice()
        {
            string priceStr = DatabaseHelper.GetConfigValue("PointCardPrice");
            if (double.TryParse(priceStr, out double price))
                PointCardPrice = price;
            else
                PointCardPrice = 10000; // 默认值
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

            // 计算消耗点数：每分钟0.1点，换算成秒就是 0.1/60 点/秒
            double pointsPerSecond = 0.1 / 60.0;
            TotalPointsConsumed = _elapsedTime.TotalSeconds * pointsPerSecond;

            // 计算消耗现金 = 点数 × 单价
            TotalCashConsumed = TotalPointsConsumed * PointCardPrice;
        }

        private void StartTimer()
        {
            if (_isRunning) return;
            _startTime = DateTime.Now - _elapsedTime; // 保留已累计时间
            _isRunning = true;
            _timer.Start();
        }

        private void PauseTimer()
        {
            if (!_isRunning) return;
            _isRunning = false;
            _timer.Stop();
        }

        private void ResetTimer()
        {
            _timer.Stop();
            _isRunning = false;
            _elapsedTime = TimeSpan.Zero;
            TotalPointsConsumed = 0;
            TotalCashConsumed = 0;
            OnPropertyChanged(nameof(ElapsedTimeDisplay));
        }

        // 是否允许开始/暂停（可根据需要添加CanExecute，此处简化）
        private bool CanStart() => !_isRunning;
        private bool CanPause() => _isRunning;

        // ---------- 记账方法 ----------
        private void AddGainRecord()
        {
            if (!string.IsNullOrWhiteSpace(ItemName) && CashAmount > 0)
            {
                GainRecords.Add(new GainRecord(ItemName, CashAmount));
                ItemName = string.Empty;
                CashAmount = 0;
                OnPropertyChanged(nameof(TotalGain));
            }
        }

        private bool CanAddGainRecord()
        {
            return !string.IsNullOrWhiteSpace(ItemName) && CashAmount > 0;
        }

        // ---------- 收益计算 ----------
        private string _startTimeText = "9:00";
        public string StartTimeText
        {
            get => _startTimeText;
            set { _startTimeText = value; OnPropertyChanged(); Recalculate(); }
        }

        private string _endTimeText = "23:00";
        public string EndTimeText
        {
            get => _endTimeText;
            set { _endTimeText = value; OnPropertyChanged(); Recalculate(); }
        }

        private int _accountCount = 5;
        public int AccountCount
        {
            get => _accountCount;
            set { _accountCount = value; OnPropertyChanged(); Recalculate(); }
        }

        private double _coinIncomeWan = 1400;
        public double CoinIncomeWan
        {
            get => _coinIncomeWan;
            set { _coinIncomeWan = value; OnPropertyChanged(); Recalculate(); }
        }

        private double _ratioRmb = 210;
        public double RatioRmb
        {
            get => _ratioRmb;
            set { _ratioRmb = value; OnPropertyChanged(); Recalculate(); }
        }

        private double _ratioCoinWan = 3000;
        public double RatioCoinWan
        {
            get => _ratioCoinWan;
            set { _ratioCoinWan = value; OnPropertyChanged(); Recalculate(); }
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
        public double IncomeRmb => RatioCoinWan > 0 ? CoinIncomeWan * RatioRmb / RatioCoinWan : 0;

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