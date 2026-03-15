using System;
using System.Data.SQLite;

namespace dnevnik
{
	internal static class Bootstrap
	{
		public static void EnsureAdmin()
		{
			using (var connection = DbHelper.GetConnection())
			{
				connection.Open();

				// Ensure roles
				using (var countRoles = new SQLiteCommand("SELECT COUNT(*) FROM [Роли]", connection))
				{
					var cnt = Convert.ToInt32(countRoles.ExecuteScalar());
					if (cnt == 0)
					{
						using (var ins = new SQLiteCommand(@"INSERT INTO [Роли] ([Название],[Описание]) VALUES 
							('Администратор', 'Полный доступ'),
							('Преподаватель', 'Доступ к оценкам и посещаемости'),
							('Студент', 'Просмотр своих данных'),
							('Родитель', 'Просмотр данных ребенка')", connection))
						{
							ins.ExecuteNonQuery();
						}
					}
				}

				// Ensure admin user
				using (var existsAdmin = new SQLiteCommand("SELECT COUNT(*) FROM [Пользователи] WHERE [Логин]='admin'", connection))
				{
					var has = Convert.ToInt32(existsAdmin.ExecuteScalar()) > 0;
					if (!has)
					{
						var hash = BCrypt.Net.BCrypt.HashPassword("admin123");
						using (var add = new SQLiteCommand(@"INSERT INTO [Пользователи] 
							([Имя],[Фамилия],[Логин],[Хеш_пароля],[Email],[RoleId],[Активен])
							VALUES ('Админ', 'Админов', 'admin', @p, 'admin@local', 1, 1)", connection))
						{
							add.Parameters.AddWithValue("@p", hash);
							add.ExecuteNonQuery();
						}
						Console.WriteLine("Создан пользователь admin / admin123");
					}
				}
			}
		}
	}
}

