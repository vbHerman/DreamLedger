using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DreamLedger.ViewModels
{
    /// <summary>
    /// 仪表盘：人民币（元）与梦幻币（万）双向换算。
    /// 默认比例 210 元 : 3000 万梦幻币，比例可修改；两侧输入金额后自动显示另一侧结果。
    /// </summary>
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private string _rmbRatioText = "210";
        public string RmbRatioText
        {
            get => _rmbRatioText;
            set { _rmbRatioText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
        }

        private string _coinRatioText = "3000";
        public string CoinRatioText
        {
            get => _coinRatioText;
            set { _coinRatioText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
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
            // 分别解析，避免 && 短路使 out 参数在返回路径上未赋值（CS0177）
            var rmbOk = double.TryParse(RmbRatioText, out rmbRatio);
            var coinOk = double.TryParse(CoinRatioText, out coinRatio);
            return rmbOk && coinOk && rmbRatio > 0 && coinRatio > 0;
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

        private void Recalculate()
        {
            RecalculateRmb();
            RecalculateCoin();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
