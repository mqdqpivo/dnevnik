using System;
using System.Data.SQLite;
using dnevnik.Utils;

namespace dnevnik
{
    public class TestLogin
    {
        public static void Run()
        {
            Console.WriteLine("=== Тестирование входа ===");
            Console.WriteLine();
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Проверяем количество пользователей
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM [Пользователи]", connection))
                    {
                        var count = Convert.ToInt32(cmd.ExecuteScalar());
                        Console.WriteLine($"Всего пользователей в базе: {count}");
                    }
                    
                    // Проверяем пользователя admin
                    Console.WriteLine("\n=== Проверка пользователя admin ===");
                    using (var cmd = new SQLiteCommand(@"SELECT [Логин], [Хеш_пароля], [Активен] FROM [Пользователи] WHERE [Логин] = 'admin'", connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var login = reader.GetString("Логин");
                                var hash = reader.GetString("Хеш_пароля");
                                var active = reader.GetInt32("Активен");
                                
                                Console.WriteLine($"✓ Пользователь найден: {login}");
                                Console.WriteLine($"  Активен: {active == 1}");
                                Console.WriteLine($"  Хеш: {hash.Substring(0, Math.Min(30, hash.Length))}...");
                                
                                // Тестируем проверку пароля
                                bool verified = BCrypt.Net.BCrypt.Verify("admin123", hash);
                                Console.WriteLine($"  Проверка пароля 'admin123': {(verified ? "✓ Действителен" : "✗ Недействителен")}");
                                
                                // Пробуем авторизоваться через DbHelper
                                Console.WriteLine("\n=== Тест DbHelper.AuthenticateUser ===");
                                var user = DbHelper.AuthenticateUser("admin", "admin123");
                                if (user != null)
                                {
                                    Console.WriteLine($"✓ Авторизация успешна!");
                                    Console.WriteLine($"  Имя: {user.Имя} {user.Фамилия}");
                                    Console.WriteLine($"  Роль: {user.Роль}");
                                }
                                else
                                {
                                    Console.WriteLine("✗ Авторизация не удалась!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("✗ Пользователь admin не найден!");
                                Console.WriteLine("\nСоздаём пользователя admin...");
                                
                                var newHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                                using (var insertCmd = new SQLiteCommand(
                                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен]) 
                                    VALUES ('Админ', 'Админов', 'admin', @hash, 'admin@school.ru', 1, 1)", connection))
                                {
                                    insertCmd.Parameters.AddWithValue("@hash", newHash);
                                    insertCmd.ExecuteNonQuery();
                                }
                                Console.WriteLine("✓ Пользователь admin создан!");
                                
                                // Повторная проверка
                                var testUser = DbHelper.AuthenticateUser("admin", "admin123");
                                if (testUser != null)
                                {
                                    Console.WriteLine("✓ Теперь авторизация работает!");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }
    }
}

