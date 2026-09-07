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
        private static string connectionString = "Data Source=DreamLedger.db";

        // 初始化数据库和表
        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Config (
                    Key TEXT PRIMARY KEY,
                    Value TEXT NOT NULL
                );
                INSERT OR IGNORE INTO Config (Key, Value) VALUES ('PointCardPrice', '10000');
            ";
            command.ExecuteNonQuery();
        }

        // 读取配置值
        public static string GetConfigValue(string key)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Value FROM Config WHERE Key = $key";
            command.Parameters.AddWithValue("$key", key);

            var result = command.ExecuteScalar();
            return result?.ToString() ?? string.Empty;
        }

        // 更新配置值
        public static void SetConfigValue(string key, string value)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE Config SET Value = $value WHERE Key = $key";
            command.Parameters.AddWithValue("$key", key);
            command.Parameters.AddWithValue("$value", value);
            command.ExecuteNonQuery();
        }
    }
}
