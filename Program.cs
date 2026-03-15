using System;
using System.Windows.Forms;

namespace dnevnik
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Проверяем аргументы командной строки
            if (args.Length > 0 && args[0].ToLower() == "smoketest")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    SmokeTest.Run();
                    Console.WriteLine("SmokeTest: OK");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SmokeTest: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "bootstrapadmin")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    Bootstrap.EnsureAdmin();
                    Console.WriteLine("BootstrapAdmin: OK");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"BootstrapAdmin: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "checkadmin")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    CheckAdmin.Run();
                    Console.WriteLine("CheckAdmin: OK");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"CheckAdmin: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "fixadmin")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    FixAdminPassword.Run();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"FixAdmin: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "showusers")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    ShowUsers.Run();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ShowUsers: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "testlogin")
            {
                try
                {
                    DbHelper.CreateDatabase();
                    TestLogin.Run();
                    Console.WriteLine("\nНажмите Enter для выхода...");
                    Console.ReadLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"TestLogin: FAIL: {ex.Message}");
                    Environment.ExitCode = 1;
                }
                return;
            }

            if (args.Length > 0 && args[0].ToLower() == "resetdb")
            {
                Console.WriteLine("=== Сброс базы данных DnevnikDB ===");
                Console.WriteLine("Это действие удалит все данные и пересоздаст базу данных!");
                Console.WriteLine("Нажмите любую клавишу для продолжения или Ctrl+C для отмены...");
                Console.ReadKey();

                try
                {
                    Console.WriteLine("Начинаем сброс базы данных...");
                    DbHelper.ForceResetDatabase();
                    Console.WriteLine("✅ База данных успешно сброшена и пересоздана!");
                    Console.WriteLine("Теперь можно запускать основное приложение.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка сброса базы данных: {ex.Message}");
                }

                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }
            
            // Проверяем аргументы командной строки для исправления данных учителей
            if (args.Length > 0 && args[0].ToLower() == "fixteachers")
            {
                Console.WriteLine("=== Исправление данных учителей ===");
                Console.WriteLine("Проверяем и исправляем связи учителей с предметами и расписанием...");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();

                try
                {
                    FixTeacherData.RunFix();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка исправления данных: {ex.Message}");
                }

                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                // Создаем базу данных
                DbHelper.CreateDatabase();
                
                // Основной цикл приложения
                while (true)
                {
                    // Показываем форму входа
                    var loginForm = new LoginForm();
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        // Если вход успешен, показываем главное меню
                        var mainMenuForm = new MainMenuForm(loginForm.CurrentUser);
                        var result = mainMenuForm.ShowDialog();
                        
                        // Если пользователь вышел (DialogResult.Cancel), возвращаемся к форме входа
                        if (result == DialogResult.Cancel)
                        {
                            continue; // Возвращаемся к началу цикла (форма входа)
                        }
                        else
                        {
                            break; // Выходим из цикла (закрытие приложения)
                        }
                    }
                    else
                    {
                        break; // Пользователь закрыл форму входа, выходим из приложения
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска приложения: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
