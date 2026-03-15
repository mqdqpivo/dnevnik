using System;
using System.Data;
using System.Data.SQLite;

namespace dnevnik
{
	internal static class SmokeTest
	{
		public static void Run()
		{
			using (var connection = DbHelper.GetConnection())
			{
				connection.Open();

				// Version and pragmas
				using (var cmd = new SQLiteCommand("select sqlite_version()", connection))
				{
					var version = Convert.ToString(cmd.ExecuteScalar());
					Console.WriteLine($"SQLite version: {version}");
				}

				using (var pragma = new SQLiteCommand("PRAGMA foreign_keys", connection))
				{
					var fk = Convert.ToInt32(pragma.ExecuteScalar());
					Console.WriteLine($"PRAGMA foreign_keys={fk}");
				}

				// Expected tables exist
				string[] expectedTables = new[] { "Роли", "Классы", "Предметы" };
				foreach (var t in expectedTables)
				{
					using (var check = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table' AND name=@n", connection))
					{
						check.Parameters.AddWithValue("@n", t);
						var exists = check.ExecuteScalar();
						if (exists == null)
						{
							throw new InvalidOperationException($"Отсутствует таблица: {t}");
						}
					}
				}

				// Non-invasive CRUD smoke in a rollback transaction on tables без FK
				using (var tx = connection.BeginTransaction())
				{
					// Роли
					ExecNonQuery(connection, "INSERT INTO [Роли] ([Название]) VALUES (@n)",
						("@n", "__smoketest__"));
					// Классы
					ExecNonQuery(connection, "INSERT INTO [Классы] ([Название], [Учебный_год]) VALUES (@n, @y)",
						("@n", "__smoketest__"), ("@y", DateTime.Now.Year));
					// Предметы
					ExecNonQuery(connection, "INSERT INTO [Предметы] ([Название]) VALUES (@n)",
						("@n", "__smoketest__"));

					// Проверим выборку параметров
					using (var sel = new SQLiteCommand("SELECT COUNT(*) FROM [Роли] WHERE [Название] = @n", connection, tx))
					{
						sel.Parameters.AddWithValue("@n", "__smoketest__");
						var c = Convert.ToInt32(sel.ExecuteScalar());
						if (c <= 0) throw new InvalidOperationException("Проверка вставки в Роли не удалась");
					}

					// Откатываем
					tx.Rollback();
				}
			}
		}

		private static void ExecNonQuery(SQLiteConnection connection, string sql, params (string, object)[] parameters)
		{
			using (var cmd = new SQLiteCommand(sql, connection))
			{
				foreach (var (name, value) in parameters)
				{
					cmd.Parameters.AddWithValue(name, value);
				}
				cmd.ExecuteNonQuery();
			}
		}
	}
}
