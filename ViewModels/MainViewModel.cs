using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DreamLedger.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DreamLedger.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private object _currentView;

        private readonly IAccountingService _accountingService;
        private readonly DashboardViewModel _dashboardViewModel;

        public MainViewModel(IAccountingService accountingService, DashboardViewModel dashboardViewModel)
        {
            _accountingService = accountingService;
            _dashboardViewModel = dashboardViewModel;
            // 初始化默认视图
            CurrentView = _dashboardViewModel;
        }

        [RelayCommand]
        private void ShowDashboard() => CurrentView = App.AppHost.Services.GetRequiredService<DashboardViewModel>();

        [RelayCommand]
        private void ShowRecord() => CurrentView = App.AppHost.Services.GetRequiredService<RecordViewModel>();

        [RelayCommand]
        private void ShowStats() => CurrentView = App.AppHost.Services.GetRequiredService<StatsViewModel>();

        [RelayCommand]
        private void ShowItems() => CurrentView = App.AppHost.Services.GetRequiredService<ItemsViewModel>();

        [RelayCommand]
        private void ShowSettings() => CurrentView = App.AppHost.Services.GetRequiredService<SettingsViewModel>();
    }
}
