using DreamLedger.Models;
using DreamLedger.Services.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Helpers
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(AppDbContext dbContext)
        {
            await dbContext.Database.EnsureCreatedAsync();

            // 可选：插入默认物品示例
            if (!dbContext.Items.Any())
            {
                dbContext.Items.Add(new Item
                {
                    Name = "金柳露",
                    IconPath = "icons/jinliulu.png",
                    Price = 250000,
                    Category = "消耗品"
                });
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
