using System;

namespace DreamLedger.Helpers
{
    /// <summary>
    /// 人民币与梦幻币兑换比例的共享配置（持久化到 Configs 表）。
    /// 记账页与物品库页共用同一份值：任一处修改后写入数据库，并通知另一处同步刷新。
    /// </summary>
    public static class ExchangeRateStore
    {
        public const string RmbKey = "ExchangeRatioRmb";
        public const string CoinKey = "ExchangeRatioCoinWan";

        public const double DefaultRmb = 210;
        public const double DefaultCoinWan = 3000;

        /// <summary>人民币比例，例如 210 元。</summary>
        public static double RmbRatio { get; private set; } = DefaultRmb;

        /// <summary>梦幻币比例（万），例如 3000 万。</summary>
        public static double CoinRatioWan { get; private set; } = DefaultCoinWan;

        /// <summary>比例变化通知，供各 ViewModel 刷新界面。</summary>
        public static event EventHandler Changed;

        /// <summary>
        /// 从 Configs 表加载比例；缺少键或值非法时回退到默认 210 : 3000。
        /// 必须在 EnsureCreated 之后调用（App.OnStartup 中）。
        /// </summary>
        public static void Load()
        {
            var rmbText = DatabaseHelper.GetConfigValue(RmbKey);
            var coinText = DatabaseHelper.GetConfigValue(CoinKey);

            RmbRatio = double.TryParse(rmbText, out var rmb) && rmb > 0 ? rmb : DefaultRmb;
            CoinRatioWan = double.TryParse(coinText, out var coin) && coin > 0 ? coin : DefaultCoinWan;
        }

        /// <summary>
        /// 更新比例并写入 Configs 表；值非法或与当前一致时不做任何事。
        /// </summary>
        public static void Update(double rmbRatio, double coinRatioWan)
        {
            if (rmbRatio <= 0 || coinRatioWan <= 0) return;
            if (Math.Abs(RmbRatio - rmbRatio) < 1e-9 &&
                Math.Abs(CoinRatioWan - coinRatioWan) < 1e-9) return;

            RmbRatio = rmbRatio;
            CoinRatioWan = coinRatioWan;
            Persist();
            Changed?.Invoke(null, EventArgs.Empty);
        }

        private static void Persist()
        {
            try
            {
                DatabaseHelper.SetConfigValue(RmbKey, RmbRatio.ToString("G"));
                DatabaseHelper.SetConfigValue(CoinKey, CoinRatioWan.ToString("G"));
            }
            catch (Exception)
            {
                // 数据库暂不可用时保留内存值，不打断界面操作
            }
        }
    }
}
