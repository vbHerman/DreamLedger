using DreamLedger.Services;
using DreamLedger.Services.Data;
using DreamLedger.Services.Data.Repositories;
using DreamLedger.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace DreamLedger
{
    public partial class App : Application
    {
        public static IHost AppHost { get; private set; }
        public App()
        {
            // 构建 Host
            var builder = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // ... 这里是你的服务注册代码 ...
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlite(DatabaseConfig.ConnectionString));
                    services.AddDbContextFactory<AppDbContext>(options =>
                        options.UseSqlite(DatabaseConfig.ConnectionString));
                    services.AddScoped<IRecordRepository, RecordRepository>();
                    services.AddTransient<RecordService>();
                    services.AddTransient<StatisticsService>();
                    services.AddTransient<ItemService>();
                    services.AddSingleton<DialogService>();

                    // 注册 ViewModel
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<DashboardViewModel>();
                    services.AddTransient<RecordViewModel>();
                    services.AddTransient<ItemsViewModel>();
                    services.AddTransient<SummonBeastViewModel>();
                    services.AddTransient<EquipmentLoadoutViewModel>();
                    services.AddTransient<GuideViewModel>();
                    services.AddTransient<SettingsViewModel>();
                    services.AddSingleton<IAccountingService, AccountingService>();
                });

            // 👇 关键修改：将构建好的 Host 赋值给静态属性
            AppHost = builder.Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 启动依赖注入容器
            await AppHost.StartAsync();

            // 确保数据库创建（包括种子数据）
            using (var scope = AppHost.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.EnsureCreatedAsync();   // 如果数据库不存在则创建，并应用 HasData 种子
            }

            // 创建主窗口，从容器获取 MainViewModel
            var mainWindow = new MainWindow
            {
                DataContext = AppHost.Services.GetRequiredService<MainViewModel>()
            };
            mainWindow.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost.StopAsync();
            AppHost.Dispose();
            base.OnExit(e);
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 注册具体的服务
            // AddSingleton 表示整个应用生命周期内只创建一个实例
            services.AddSingleton<IAccountingService, AccountingService>();

            // 注册你的ViewModels（瞬时模式，每次请求都新建实例）
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<MainViewModel>();
            // ... 注册其他 ViewModels

            // 注册主窗口
            services.AddSingleton<MainWindow>();
        }
    }

}
