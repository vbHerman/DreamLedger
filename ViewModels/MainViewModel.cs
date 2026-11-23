using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DreamLedger.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // 子 ViewModel
        public RecordViewModel RecordVM { get; }
        public ItemsViewModel ItemsVM { get; }
        public SummonBeastViewModel SummonBeastVM { get; }

        // 导航属性
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        // 导航命令
        public ICommand ShowDashboardCommand { get; private set; }
        public ICommand ShowRecordCommand { get; private set; }
        public ICommand ShowStatsCommand { get; private set; }
        public ICommand ShowItemsCommand { get; private set; }
        public ICommand ShowSummonBeastCommand { get; private set; }
        public ICommand ShowSettingsCommand { get; private set; }

        // 构造函数（依赖注入）
        public MainViewModel(RecordViewModel recordViewModel, ItemsViewModel itemsViewModel,
                             SummonBeastViewModel summonBeastViewModel)
        {
            RecordVM = recordViewModel;
            ItemsVM = itemsViewModel;
            SummonBeastVM = summonBeastViewModel;

            // 初始化命令（使用 this. 赋值）
            ShowDashboardCommand = new RelayCommand(() => CurrentView = new DashboardView());
            ShowRecordCommand = new RelayCommand(() =>
            {
                var view = new RecordView();
                view.DataContext = RecordVM;   // 绑定到子 ViewModel
                CurrentView = view;
            });
            ShowStatsCommand = new RelayCommand(() => CurrentView = new StatsView());
            ShowItemsCommand = new RelayCommand(() =>
            {
                var view = new ItemsView();
                view.DataContext = ItemsVM;   // 绑定到子 ViewModel
                CurrentView = view;
            });
            ShowSummonBeastCommand = new RelayCommand(() =>
            {
                var view = new SummonBeastView();
                view.DataContext = SummonBeastVM;   // 绑定到子 ViewModel
                CurrentView = view;
            });
            ShowSettingsCommand = new RelayCommand(() => CurrentView = new SettingsView());

            // 默认显示记账页
            ShowRecordCommand.Execute(null);
        }

        // INotifyPropertyChanged 实现...
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}