using System;
using System.Data.SQLite;
using System.IO;
using System.Configuration;
using dnevnik;

namespace dnevnik.Tests
{
    public static class TestHelpers
    {
        private static string testDbPath = "test_dnevnik.db";
        
        public static void SetupTestDatabase()
        {
            // Удаляем тестовую БД если существует
            if (File.Exists(testDbPath))
            {
                File.Delete(testDbPath);
            }
            
            // Создаем новую тестовую БД
            dnevnik.DbHelper.CreateDatabase();
        }
        
        public static void CleanupTestDatabase()
        {
            if (File.Exists(testDbPath))
            {
                // Закрываем все соединения
                SQLiteConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                
                // Удаляем файл БД
                try
                {
                    File.Delete(testDbPath);
                }
                catch { }
            }
        }
        
        public static void ExecuteNonQuery(string query, params (string, object)[] parameters)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    foreach (var (name, value) in parameters)
                    {
                        command.Parameters.AddWithValue(name, value);
                    }
                    command.ExecuteNonQuery();
                }
            }
        }
        
        public static object? ExecuteScalar(string query, params (string, object)[] parameters)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    foreach (var (name, value) in parameters)
                    {
                        command.Parameters.AddWithValue(name, value);
                    }
                    var result = command.ExecuteScalar();
                    return result == DBNull.Value ? null : result;
                }
            }
        }
        
        public static int CreateTestUser(string login, string password, int roleId, int? classId = null, bool active = true)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var query = @"
                INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [ClassId], [Активен])
                VALUES ('Test', 'User', @login, @hash, @email, @roleId, @classId, @active);
                SELECT last_insert_rowid();
            ";
            
            var email = $"{login}@test.ru";
            var result = ExecuteScalar(query, 
                ("@login", login),
                ("@hash", hash),
                ("@email", email),
                ("@roleId", roleId),
                ("@classId", classId ?? (object)DBNull.Value),
                ("@active", active ? 1 : 0));
            
            return result != null ? Convert.ToInt32(result) : 0;
        }
        
        public static int CreateTestClass(string name, int year)
        {
            var query = @"
                INSERT INTO [Классы] ([Название], [Учебный_год])
                VALUES (@name, @year);
                SELECT last_insert_rowid();
            ";
            
            var result = ExecuteScalar(query, ("@name", name), ("@year", year));
            return result != null ? Convert.ToInt32(result) : 0;
        }
        
        public static int CreateTestSubject(string name)
        {
            var query = @"
                INSERT INTO [Предметы] ([Название])
                VALUES (@name);
                SELECT last_insert_rowid();
            ";
            
            var result = ExecuteScalar(query, ("@name", name));
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}

