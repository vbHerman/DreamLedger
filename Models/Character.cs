using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class Character
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Server { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
