using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DreamLedger.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // 子 ViewModel
        public DashboardViewModel DashboardVM { get; }
        public RecordViewModel RecordVM { get; }
        public ItemsViewModel ItemsVM { get; }
        public SummonBeastViewModel SummonBeastVM { get; }
        public EquipmentLoadoutViewModel EquipmentLoadoutVM { get; }
        public GuideViewModel GuideVM { get; }
        public SettingsViewModel SettingsVM { get; }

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
        public ICommand ShowItemsCommand { get; private set; }
        public ICommand ShowSummonBeastCommand { get; private set; }
        public ICommand ShowEquipmentLoadoutCommand { get; private set; }
        public ICommand ShowGuideCommand { get; private set; }
        public ICommand ShowSettingsCommand { get; private set; }

        // 构造函数（依赖注入）
        public MainViewModel(DashboardViewModel dashboardViewModel,
                             RecordViewModel recordViewModel, ItemsViewModel itemsViewModel,
                             SummonBeastViewModel summonBeastViewModel,
                             EquipmentLoadoutViewModel equipmentLoadoutViewModel,
                             GuideViewModel guideViewModel,
                             SettingsViewModel settingsViewModel)
        {
            DashboardVM = dashboardViewModel;
            RecordVM = recordViewModel;
            ItemsVM = itemsViewModel;
            SummonBeastVM = summonBeastViewModel;
            EquipmentLoadoutVM = equipmentLoadoutViewModel;
            GuideVM = guideViewModel;
            SettingsVM = settingsViewModel;

            // 初始化命令（使用 this. 赋值）
            ShowDashboardCommand = new RelayCommand(() =>
            {
                var view = new DashboardView();
                view.DataContext = DashboardVM;   // 绑定到子 ViewModel
                CurrentView = view;
            });
            ShowRecordCommand = new RelayCommand(() =>
            {
                var view = new RecordView();
                view.DataContext = RecordVM;   // 绑定到子 ViewModel
                CurrentView = view;
            });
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
            ShowEquipmentLoadoutCommand = new RelayCommand(() =>
            {
                var view = new EquipmentLoadoutView();
                view.DataContext = EquipmentLoadoutVM;
                CurrentView = view;
            });
            ShowGuideCommand = new RelayCommand(() =>
            {
                var view = new GuideView();
                view.DataContext = GuideVM;
                CurrentView = view;
            });
            ShowSettingsCommand = new RelayCommand(() =>
            {
                var view = new SettingsView();
                view.DataContext = SettingsVM;
                CurrentView = view;
            });

            // 默认显示记账页
            ShowRecordCommand.Execute(null);
        }

        // INotifyPropertyChanged 实现...
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
