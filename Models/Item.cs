using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Models
{
    public class Item : INotifyPropertyChanged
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

        private bool _isSelected;

        // 仅用于列表勾选，不写入数据库
        [NotMapped]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
