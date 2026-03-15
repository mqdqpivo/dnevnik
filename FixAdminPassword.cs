using System;
using System.Data.SQLite;
using dnevnik.Utils;

namespace dnevnik
{
    public class FixAdminPassword
    {
        public static void Run()
        {
            Console.WriteLine("=== Исправление пароля admin ===");
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    // Получаем информацию о пользователе admin
                    using (var cmd = new SQLiteCommand("SELECT [Id], [Логин], [Хеш_пароля], [Активен] FROM [Пользователи] WHERE [Логин] = 'admin'", connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var userId = reader.GetInt32("Id");
                                var hash = reader.GetString("Хеш_пароля");
                                var active = reader.GetInt32("Активен");
                                
                                Console.WriteLine($"✓ Найден пользователь admin (ID: {userId})");
                                Console.WriteLine($"  Активен: {active}");
                                Console.WriteLine($"  Текущий хеш: {hash.Substring(0, Math.Min(30, hash.Length))}...");
                                
                                // Проверяем, работает ли текущий пароль
                                bool valid = BCrypt.Net.BCrypt.Verify("admin123", hash);
                                Console.WriteLine($"  Проверка пароля admin123: {(valid ? "✓ Действителен" : "✗ Недействителен")}");
                                
                                if (!valid)
                                {
                                    Console.WriteLine("\nОбновляем пароль...");
                                    var newHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                                    using (var updateCmd = new SQLiteCommand(
                                        "UPDATE [Пользователи] SET [Хеш_пароля] = @hash WHERE [Id] = @id", connection))
                                    {
                                        updateCmd.Parameters.AddWithValue("@hash", newHash);
                                        updateCmd.Parameters.AddWithValue("@id", userId);
                                        updateCmd.ExecuteNonQuery();
                                    }
                                    Console.WriteLine("✓ Пароль обновлен успешно!");
                                    
                                    // Проверяем новый пароль
                                    valid = BCrypt.Net.BCrypt.Verify("admin123", newHash);
                                    Console.WriteLine($"  Проверка нового пароля: {(valid ? "✓ Действителен" : "✗ Недействителен")}");
                                }
                                
                                if (active == 0)
                                {
                                    Console.WriteLine("\nАктивируем пользователя...");
                                    using (var updateCmd = new SQLiteCommand(
                                        "UPDATE [Пользователи] SET [Активен] = 1 WHERE [Id] = @id", connection))
                                    {
                                        updateCmd.Parameters.AddWithValue("@id", userId);
                                        updateCmd.ExecuteNonQuery();
                                    }
                                    Console.WriteLine("✓ Пользователь активирован!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("✗ Пользователь admin не найден!");
                                Console.WriteLine("\nСоздаем пользователя admin...");
                                
                                // Сначала проверяем, есть ли роли
                                bool hasRoles = false;
                                using (var roleCmd = new SQLiteCommand("SELECT COUNT(*) FROM [Роли]", connection))
                                {
                                    hasRoles = Convert.ToInt32(roleCmd.ExecuteScalar()) > 0;
                                }
                                
                                if (!hasRoles)
                                {
                                    Console.WriteLine("Создаем роли...");
                                using (var roleCmd = new SQLiteCommand(@"INSERT INTO [Роли] ([Название],[Описание]) VALUES 
                                        ('Администратор', 'Полный доступ'),
                                        ('Преподаватель', 'Доступ к оценкам'),
                                        ('Студент', 'Просмотр своих данных'),
                                        ('Родитель', 'Просмотр данных ребенка')", connection))
                                    {
                                        roleCmd.ExecuteNonQuery();
                                    }
                                    Console.WriteLine("✓ Роли созданы");
                                }
                                
                                // Создаем пользователя
                                var passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                                using (var insertCmd = new SQLiteCommand(
                                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен]) 
                                    VALUES ('Админ', 'Админов', 'admin', @hash, 'admin@school.ru', 1, 1)", connection))
                                {
                                    insertCmd.Parameters.AddWithValue("@hash", passwordHash);
                                    insertCmd.ExecuteNonQuery();
                                }
                                Console.WriteLine("✓ Пользователь admin создан с паролем admin123");
                            }
                        }
                    }
                    
                    Console.WriteLine("\n=== Готово! ===");
                    Console.WriteLine("Теперь вы можете войти с логином 'admin' и паролем 'admin123'");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }
            
            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}

