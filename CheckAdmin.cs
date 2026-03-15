using System;
using System.Data.SQLite;
using dnevnik.Utils;

namespace dnevnik
{
    public class CheckAdmin
    {
        public static void Run()
        {
            Console.WriteLine("=== Проверка пользователя admin ===");
            Console.WriteLine();
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Проверяем наличие пользователя admin
                    using (var cmd = new SQLiteCommand(
                        "SELECT [Id], [Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [Активен], [RoleId] FROM [Пользователи] WHERE [Логин] = 'admin'", connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var userId = reader.GetInt32("Id");
                                var name = reader.GetString("Имя");
                                var lastName = reader.GetString("Фамилия");
                                var login = reader.GetString("Логин");
                                var hash = reader.GetString("Хеш_пароля");
                                var email = reader.GetString("Email");
                                var active = reader.GetInt32("Активен");
                                var roleId = reader.GetInt32("RoleId");
                                
                                Console.WriteLine($"✓ Пользователь admin найден:");
                                Console.WriteLine($"  ID: {userId}");
                                Console.WriteLine($"  Имя: {name} {lastName}");
                                Console.WriteLine($"  Логин: {login}");
                                Console.WriteLine($"  Email: {email}");
                                Console.WriteLine($"  RoleId: {roleId}");
                                Console.WriteLine($"  Активен: {(active == 1 ? "Да" : "Нет")}");
                                Console.WriteLine($"  Хеш: {hash.Substring(0, Math.Min(30, hash.Length))}...");
                                
                                // Проверяем пароль
                                bool valid = BCrypt.Net.BCrypt.Verify("admin123", hash);
                                Console.WriteLine($"  Проверка пароля 'admin123': {(valid ? "✓ Действителен" : "✗ Недействителен")}");
                            }
                            else
                            {
                                Console.WriteLine("✗ Пользователь admin не найден!");
                                Console.WriteLine();
                                Console.WriteLine("Для создания пользователя admin запустите:");
                                Console.WriteLine("  dnevnik.exe bootstrapadmin");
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
