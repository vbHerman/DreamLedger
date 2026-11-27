using System.Collections.ObjectModel;

namespace DreamLedger.Models
{
    // 攻略正文使用纯文本/Markdown 保存，不做富文本 XAML 持久化
    public class Guide
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = "副本";     // 副本/活动/技巧
        public string Difficulty { get; set; } = "简单";   // 简单/困难
        public string Content { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public Guide Clone() => (Guide)MemberwiseClone();

        public void CopyFrom(Guide other)
        {
            Title = other.Title;
            Category = other.Category;
            Difficulty = other.Difficulty;
            Content = other.Content;
            ImagePath = other.ImagePath;
            UpdatedAt = other.UpdatedAt;
        }
    }

    // 左侧 TreeView 的分类节点，不入库
    public class GuideCategoryNode
    {
        public string Name { get; set; } = string.Empty;
        public ObservableCollection<Guide> Guides { get; } = new ObservableCollection<Guide>();
    }
}
