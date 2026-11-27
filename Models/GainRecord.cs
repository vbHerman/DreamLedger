using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class GainRecord
    {
        public GainRecord()
        {
        }

        public GainRecord(string itemName, double cashAmount)
        {
            ItemName = itemName;
            CashAmount = cashAmount;
            RecordTime = DateTime.Now;
        }

        public int Id { get; set; }                     // 主键
        public string ItemName { get; set; }            // 物品名称
        public double CashAmount { get; set; }          // 现金（单位：万两，可含小数）
        public DateTime RecordTime { get; set; }        // 记录时间
    }
}
