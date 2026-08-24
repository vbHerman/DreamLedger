using DreamLedger.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DreamLedger
{
    public class RecordViewModel : INotifyPropertyChanged
    {
        // 记录集合
        private ObservableCollection<GainRecord> _gainRecords;
        public ObservableCollection<GainRecord> GainRecords
        {
            get => _gainRecords;
            set { _gainRecords = value; OnPropertyChanged(); }
        }

        // 输入绑定
        private string _itemName;
        public string ItemName
        {
            get => _itemName;
            set { _itemName = value; OnPropertyChanged(); }
        }

        private int _cashAmount;
        public int CashAmount
        {
            get => _cashAmount;
            set { _cashAmount = value; OnPropertyChanged(); }
        }

        // 总收益（只读）
        public int TotalGain => GainRecords?.Sum(r => r.CashAmount) ?? 0;

        // 添加命令
        public ICommand AddGainRecordCommand { get; }

        public RecordViewModel()
        {
            GainRecords = new ObservableCollection<GainRecord>();
            AddGainRecordCommand = new RelayCommand(AddGainRecord, CanAddGainRecord);
        }

        private void AddGainRecord()
        {
            if (!string.IsNullOrWhiteSpace(ItemName) && CashAmount > 0)
            {
                GainRecords.Add(new GainRecord(ItemName, CashAmount));
                ItemName = string.Empty;
                CashAmount = 0;
                OnPropertyChanged(nameof(TotalGain)); // 通知总收益更新
            }
        }

        private bool CanAddGainRecord()
        {
            return !string.IsNullOrWhiteSpace(ItemName) && CashAmount > 0;
        }

        // INotifyPropertyChanged 实现
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
