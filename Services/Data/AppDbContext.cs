using DreamLedger.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Services.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Character> Characters { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Record> Records { get; set; }
        public DbSet<SummonBeast> SummonBeasts { get; set; }
        public DbSet<EquipmentLoadout> EquipmentLoadouts { get; set; }
        public DbSet<Guide> Guides { get; set; }
        public DbSet<GainRecord> GainRecords { get; set; }
        public DbSet<Config> Configs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 种子数据：默认点卡单价（1.43 两/点）与人民币/梦幻币兑换比例（210 : 3000 万）
            modelBuilder.Entity<Config>().HasData(
                new Config { Id = 1, Key = "PointCardPrice", Value = "1.43", Description = "每点点卡对应的现金（两）" },
                new Config { Id = 2, Key = "ExchangeRatioRmb", Value = "210", Description = "兑换比例：人民币（元）" },
                new Config { Id = 3, Key = "ExchangeRatioCoinWan", Value = "3000", Description = "兑换比例：梦幻币（万）" }
            );
        }
    }
}
