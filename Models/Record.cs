using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class Record
    {
        public int Id { get; set; }
        public int CharacterId { get; set; }
        public int? ItemId { get; set; }
        public string ItemName { get; set; }   // 快照
        public long Price { get; set; }        // 快照单价
        public int Quantity { get; set; } = 1;
        public long TotalAmount => Price * Quantity;   // 只读属性（不存库）
        public int Type { get; set; }          // 0:支出, 1:收入
        public DateTime OccurredAt { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 导航属性
        public Character Character { get; set; }
        public Item Item { get; set; }
    }
}
