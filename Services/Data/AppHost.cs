using DreamLedger;
using DreamLedger.Services.Data;
using DreamLedger.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection ;
using System;
namespace DreamLedger.Services.Data
{
    public static class AppHost
    {
        public static IServiceProvider Services { get; private set; }

        public static async Task StartAsync()
        {
            var services = new ServiceCollection();

            // 注册 DbContext（使用 SQLite）
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(DatabaseConfig.ConnectionString));

            // 注册 ViewModels（生命周期根据需求）
            services.AddSingleton<MainViewModel>();           // 主 ViewModel 单例
            services.AddTransient<RecordViewModel>();         // 每次获取新实例（或 Scoped）

            // 注册其他视图模型（如有）

            Services = services.BuildServiceProvider();
            await Task.CompletedTask;
        }
    }
}