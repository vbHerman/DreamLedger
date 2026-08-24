using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class GainRecord
    {
        public string ItemName { get; set; }
        public int CashAmount { get; set; }          // 现金单位为“万”或具体数值，按需
        public DateTime RecordTime { get; set; }

        public GainRecord(string itemName, int cashAmount)
        {
            ItemName = itemName;
            CashAmount = cashAmount;
            RecordTime = DateTime.Now;
        }
    }
}
