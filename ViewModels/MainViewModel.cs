using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DreamLedger
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // 子 ViewModel 实例（可暴露给其他视图使用）
        public RecordViewModel RecordVM { get; } = new RecordViewModel();

        // 导航属性
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        // 导航命令
        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowRecordCommand { get; }
        public ICommand ShowStatsCommand { get; }
        public ICommand ShowItemsCommand { get; }
        public ICommand ShowSettingsCommand { get; }

        public MainViewModel()
        {
            // 导航命令的实现：创建视图并设置 DataContext
            ShowDashboardCommand = new RelayCommand(() =>
            {
                var view = new DashboardView();
                // 如果有对应的 ViewModel，可以在这里设置
                // view.DataContext = new DashboardViewModel();
                CurrentView = view;
            });

            ShowRecordCommand = new RelayCommand(() =>
            {
                var view = new RecordView();
                view.DataContext = RecordVM; // 绑定到子 ViewModel
                CurrentView = view;
            });

            // 其他命令类似（暂时用占位视图）
            ShowStatsCommand = new RelayCommand(() => CurrentView = new StatsView());
            ShowItemsCommand = new RelayCommand(() => CurrentView = new ItemsView());
            ShowSettingsCommand = new RelayCommand(() => CurrentView = new SettingsView());

            // 默认显示记账页面
            ShowRecordCommand.Execute(null);
        }

        // INotifyPropertyChanged 实现...
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
