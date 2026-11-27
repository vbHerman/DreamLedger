using System.Text;

namespace DreamLedger.Helpers
{
    // 轻量拼音匹配：覆盖常见物品/分类用字，不依赖第三方包
    public static class PinyinHelper
    {
        private static readonly Dictionary<char, string> Map = new()
        {
            ['黑'] = "hei", ['白'] = "bai", ['红'] = "hong", ['黄'] = "huang", ['蓝'] = "lan", ['绿'] = "lv",
            ['紫'] = "zi", ['金'] = "jin", ['银'] = "yin", ['铜'] = "tong", ['铁'] = "tie", ['玉'] = "yu",
            ['宝'] = "bao", ['石'] = "shi", ['玛'] = "ma", ['瑙'] = "nao", ['太'] = "tai", ['阳'] = "yang",
            ['月'] = "yue", ['亮'] = "liang", ['光'] = "guang", ['芒'] = "mang", ['翡'] = "fei", ['翠'] = "cui",
            ['星'] = "xing", ['辉'] = "hui", ['五'] = "wu", ['色'] = "se", ['灵'] = "ling", ['尘'] = "chen",
            ['舍'] = "she", ['利'] = "li", ['子'] = "zi", ['书'] = "shu", ['强'] = "qiang", ['化'] = "hua",
            ['精'] = "jing", ['英'] = "ying", ['神'] = "shen", ['奇'] = "qi", ['珍'] = "zhen", ['贵'] = "gui",
            ['药'] = "yao", ['品'] = "pin", ['丹'] = "dan", ['符'] = "fu", ['材'] = "cai", ['料'] = "liao",
            ['装'] = "zhuang", ['备'] = "bei", ['武'] = "wu", ['器'] = "qi", ['戒'] = "jie", ['指'] = "zhi",
            ['项'] = "xiang", ['链'] = "lian", ['手'] = "shou", ['镯'] = "zhuo", ['鞋'] = "xie", ['帽'] = "mao",
            ['衣'] = "yi", ['腰'] = "yao", ['带'] = "dai", ['宠'] = "chong", ['物'] = "wu", ['召'] = "zhao",
            ['唤'] = "huan", ['兽'] = "shou", ['技'] = "ji", ['能'] = "neng", ['经'] = "jing", ['验'] = "yan",
            ['任'] = "ren", ['务'] = "wu", ['副'] = "fu", ['本'] = "ben", ['活'] = "huo", ['动'] = "dong",
            ['周'] = "zhou", ['末'] = "mo", ['日'] = "ri", ['常'] = "chang", ['比'] = "bi", ['何'] = "he",
            ['数'] = "shu", ['字'] = "zi", ['魔'] = "mo", ['要'] = "yao", ['诀'] = "jue", ['攻'] = "gong",
            ['防'] = "fang", ['速'] = "su", ['血'] = "xue", ['气'] = "qi", ['法'] = "fa", ['伤'] = "shang",
            ['木'] = "mu", ['水'] = "shui", ['火'] = "huo", ['土'] = "tu", ['风'] = "feng", ['雷'] = "lei",
            ['电'] = "dian", ['冰'] = "bing", ['毒'] = "du", ['高'] = "gao", ['级'] = "ji", ['低'] = "di",
            ['大'] = "da", ['小'] = "xiao", ['中'] = "zhong", ['类'] = "lei", ['未'] = "wei", ['分'] = "fen"
        };

        public static string GetFullPinyin(string text)
        {
            var builder = new StringBuilder();
            foreach (var c in text ?? string.Empty)
                builder.Append(Map.TryGetValue(c, out var pinyin) ? pinyin : c.ToString());
            return builder.ToString();
        }

        public static string GetInitials(string text)
        {
            var builder = new StringBuilder();
            foreach (var c in text ?? string.Empty)
            {
                if (Map.TryGetValue(c, out var pinyin) && pinyin.Length > 0)
                    builder.Append(pinyin[0]);
            }
            return builder.ToString();
        }

        public static bool Matches(string? text, string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return true;
            if (text == null) return false;

            var key = keyword.Trim().ToLowerInvariant();
            return text.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   GetFullPinyin(text).IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   GetInitials(text).IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
