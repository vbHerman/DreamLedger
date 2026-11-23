using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IconPath { get; set; }   // 相对路径
        public double Price { get; set; }      // 单价（可含小数）
        public double MerchantPrice { get; set; } // 商人价格
        public double CbgPrice { get; set; }      // CBG价格
        public string Category { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
