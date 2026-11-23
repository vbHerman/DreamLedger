using DreamLedger.Services.Data;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DreamLedger.Helpers
{
    public static class DatabaseHelper
    {
        // 与 EF Core 共用同一个数据库文件和表（表名由 DbSet<Config> 决定，为 Configs）
        private const string connectionString = DatabaseConfig.ConnectionString;

        // 初始化数据库和表（与 EF Core 生成的结构保持一致）
        // 注意：应用启动时 EnsureCreated 已负责建表，此方法仅用于脱离 EF 的独立场景
        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Configs (
                    Id INTEGER NOT NULL CONSTRAINT PK_Configs PRIMARY KEY AUTOINCREMENT,
                    Key TEXT NULL,
                    Value TEXT NULL,
                    Description TEXT NULL
                );
                INSERT OR IGNORE INTO Configs (Id, Key, Value, Description)
                VALUES (1, 'PointCardPrice', '10000', '每点点卡对应的现金（两）');
            ";
            command.ExecuteNonQuery();
        }

        // 读取配置值（库或表不存在时回落空串，由调用方使用默认值）
        public static string GetConfigValue(string key)
        {
            try
            {
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "SELECT Value FROM Configs WHERE Key = $key";
                command.Parameters.AddWithValue("$key", key);

                var result = command.ExecuteScalar();
                return result?.ToString() ?? string.Empty;
            }
            catch (SqliteException)
            {
                return string.Empty;
            }
        }

        // 更新配置值
        public static void SetConfigValue(string key, string value)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Configs SET Value = $value WHERE Key = $key";
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);
            command.ExecuteNonQuery();
        }
    }
}
