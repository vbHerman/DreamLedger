using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class Config
    {
        public int Id { get; set; }
        public string Key { get; set; }                 // 配置键，例如 "PointCardPrice"
        public string Value { get; set; }               // 配置值（字符串形式存储）
        public string Description { get; set; }         // 描述（可选）
    }
}
