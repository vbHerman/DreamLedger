using DreamLedger.Models;
using DreamLedger.Services.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;

namespace DreamLedger.Helpers
{
    public static class DatabaseHelper
    {
        private static readonly DbContextOptions<AppDbContext> Options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(DatabaseConfig.ConnectionString)
                .Options;

        private static AppDbContext CreateContext() => new AppDbContext(Options);

        public static void InitializeDatabase()
        {
            using var db = CreateContext();
            db.Database.EnsureCreated();

            // EnsureCreated 不会给已有库补建缺失表；EF Core 没有单表创建 API，DDL 仍通过 EF 执行
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS Configs (
                    Id INTEGER NOT NULL CONSTRAINT PK_Configs PRIMARY KEY AUTOINCREMENT,
                    Key TEXT NULL,
                    Value TEXT NULL,
                    Description TEXT NULL
                );");

            if (!db.Configs.Any(c => c.Key == "PointCardPrice"))
            {
                db.Configs.Add(new Config
                {
                    Key = "PointCardPrice",
                    Value = "1.43",
                    Description = "每点点卡对应的现金（两）"
                });
                db.SaveChanges();
            }
        }

        public static string GetConfigValue(string key)
        {
            try
            {
                using var db = CreateContext();
                return db.Configs.AsNoTracking()
                                 .FirstOrDefault(c => c.Key == key)?.Value ?? string.Empty;
            }
            catch (SqliteException)
            {
                return string.Empty;
            }
        }

        public static void SetConfigValue(string key, string value)
        {
            using var db = CreateContext();

            var config = db.Configs.FirstOrDefault(c => c.Key == key);
            if (config == null)
            {
                db.Configs.Add(new Config
                {
                    Key = key,
                    Value = value,
                    Description = string.Empty
                });
            }
            else
            {
                config.Value = value;
            }

            db.SaveChanges();
        }
    }
}
