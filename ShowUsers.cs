using System;
using System.Data.SQLite;
using dnevnik.Utils;

namespace dnevnik
{
    public class ShowUsers
    {
        public static void Run()
        {
            Console.WriteLine("=== Пользователи в базе данных ===");
            Console.WriteLine();
            
            try
            {
                using (var connection = DbHelper.GetConnection())
                {
                    connection.Open();
                    
                    var query = @"
                        SELECT u.[Логин], u.[Имя], u.[Фамилия], u.[Email], r.[Название] as [Роль], u.[Активен]
                        FROM [Пользователи] u
                        INNER JOIN [Роли] r ON u.[RoleId] = r.[Id]
                        ORDER BY r.[Название], u.[Логин]
                    ";
                    
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            Console.WriteLine("Логин\t\tИмя\t\tФамилия\t\tEmail\t\t\tРоль\t\t\tАктивен");
                            Console.WriteLine(new string('-', 120));
                            
                            while (reader.Read())
                            {
                                var login = reader.GetString("Логин");
                                var name = reader.GetString("Имя");
                                var lastName = reader.GetString("Фамилия");
                                var email = reader.GetString("Email");
                                var role = reader.GetString("Роль");
                                var active = reader.GetInt32("Активен") == 1 ? "Да" : "Нет";
                                
                                Console.WriteLine($"{login}\t\t{name}\t\t{lastName}\t\t{email}\t\t{role}\t\t{active}");
                            }
                        }
                    }
                    
                    Console.WriteLine();
                    Console.WriteLine(new string('-', 120));
                    Console.WriteLine();
                    Console.WriteLine("Стандартные пароли:");
                    Console.WriteLine("- admin: admin123");
                    Console.WriteLine("- teacher_*: teacher123");
                    Console.WriteLine("- student_*: student123");
                    Console.WriteLine("- parent_*: parent123");
                    Console.WriteLine();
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
