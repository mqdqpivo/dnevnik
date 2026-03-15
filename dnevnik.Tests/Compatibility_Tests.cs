using System;
using System.Data.SQLite;
using System.Configuration;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Тестирование совместимости
    /// Требования ТЗ п.4.3, п.4.5: Windows 10/11, SQLite/MS SQL Server
    /// </summary>
    public class Compatibility_Tests : IDisposable
    {
        public Compatibility_Tests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Совместимость с SQLite

        [Fact]
        public void SQLite_ConnectionString_Valid()
        {
            // Проверяем, что строка подключения корректна
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            Assert.NotNull(connectionString);
            Assert.Contains("Data Source", connectionString);
        }

        [Fact]
        public void SQLite_CanConnect()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                Assert.Equal(System.Data.ConnectionState.Open, connection.State);
            }
        }

        [Fact]
        public void SQLite_ForeignKeysEnabled()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand("PRAGMA foreign_keys", connection))
                {
                    var result = command.ExecuteScalar();
                    Assert.Equal(1, Convert.ToInt32(result));
                }
            }
        }

        [Fact]
        public void SQLite_UnicodeSupport()
        {
            // Проверяем поддержку Unicode (кириллица)
            var hash = BCrypt.Net.BCrypt.HashPassword("pass123");
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Отчество], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                  VALUES ('Александр', 'Пушкин', 'Сергеевич', 'unicode_test', @hash, 'unicode@test.ru', 3, 1)",
                ("@hash", hash));

            var name = TestHelpers.ExecuteScalar(
                "SELECT [Имя] FROM [Пользователи] WHERE [Логин] = 'unicode_test'");
            Assert.Equal("Александр", name?.ToString());
        }

        [Fact]
        public void SQLite_DateTimeFormat()
        {
            // Проверяем формат даты/времени
            var userId = TestHelpers.CreateTestUser("datetime_test", "pass123", 3);
            
            var createdDate = TestHelpers.ExecuteScalar(
                "SELECT [Дата_создания] FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            
            Assert.NotNull(createdDate);
            // SQLite хранит даты в формате ISO 8601
            Assert.Matches(@"\d{4}-\d{2}-\d{2}", createdDate.ToString() ?? "");
        }

        [Fact]
        public void SQLite_TransactionSupport()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var command = new SQLiteCommand(
                        @"INSERT INTO [Классы] ([Название], [Учебный_год]) VALUES ('TransTest', 2024)",
                        connection, transaction);
                    command.ExecuteNonQuery();
                    
                    transaction.Rollback();
                }

                // Проверяем, что данные не сохранились
                using (var checkCommand = new SQLiteCommand(
                    "SELECT COUNT(*) FROM [Классы] WHERE [Название] = 'TransTest'", connection))
                {
                    var count = checkCommand.ExecuteScalar();
                    Assert.Equal(0, Convert.ToInt32(count));
                }
            }
        }

        #endregion

        #region Совместимость типов данных

        [Fact]
        public void DataTypes_Integer_Stored()
        {
            var classId = TestHelpers.CreateTestClass("IntTest", 2024);
            
            var year = TestHelpers.ExecuteScalar(
                "SELECT [Учебный_год] FROM [Классы] WHERE [Id] = @id",
                ("@id", classId));
            
            Assert.Equal(2024, Convert.ToInt32(year));
        }

        [Fact]
        public void DataTypes_Text_Stored()
        {
            var subjectId = TestHelpers.CreateTestSubject("Тестовый предмет с длинным названием");
            
            var name = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Предметы] WHERE [Id] = @id",
                ("@id", subjectId));
            
            Assert.Equal("Тестовый предмет с длинным названием", name?.ToString());
        }

        [Fact]
        public void DataTypes_Boolean_AsInteger()
        {
            // SQLite хранит boolean как INTEGER (0/1)
            var userId = TestHelpers.CreateTestUser("bool_test", "pass123", 3, null, true);
            
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            
            Assert.Equal(1, Convert.ToInt32(isActive));
        }

        [Fact]
        public void DataTypes_Null_Handled()
        {
            // Проверяем обработку NULL значений
            var userId = TestHelpers.CreateTestUser("null_test", "pass123", 3, null);
            
            var classId = TestHelpers.ExecuteScalar(
                "SELECT [ClassId] FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            
            Assert.Null(classId);
        }

        #endregion

        #region Совместимость кодировок

        [Theory]
        [InlineData("Привет мир")] // Кириллица
        [InlineData("Hello World")] // Латиница
        [InlineData("Ёё Йй Щщ")] // Специальные кириллические символы
        [InlineData("№ § © ® ™")] // Специальные символы
        [InlineData("日本語")] // Японские иероглифы (если поддерживается)
        public void Encoding_VariousCharsets_Supported(string text)
        {
            var subjectId = TestHelpers.CreateTestSubject(text);
            
            var savedText = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Предметы] WHERE [Id] = @id",
                ("@id", subjectId));
            
            Assert.Equal(text, savedText?.ToString());
        }

        #endregion

        #region Совместимость форматов данных (ТЗ п.4.5)

        [Fact]
        public void Format_DateISO8601_Supported()
        {
            // Проверяем поддержку формата даты ISO 8601
            var classId = TestHelpers.CreateTestClass("DateFormatClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("DateFormatSubject");
            var teacherId = TestHelpers.CreateTestUser("date_format_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("date_format_student", "pass123", 3, classId);

            var isoDate = "2024-06-15";
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, @date)",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId),
                ("@date", isoDate));

            var savedDate = TestHelpers.ExecuteScalar(
                "SELECT [Дата_оценки] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            
            Assert.Contains("2024-06-15", savedDate?.ToString() ?? "");
        }

        #endregion

        #region Совместимость с .NET

        [Fact]
        public void DotNet_BCryptLibrary_Works()
        {
            // Проверяем работу библиотеки BCrypt
            var password = "testpassword";
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            
            Assert.NotNull(hash);
            Assert.True(BCrypt.Net.BCrypt.Verify(password, hash));
        }

        [Fact]
        public void DotNet_ConfigurationManager_Works()
        {
            // Проверяем работу ConfigurationManager
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"];
            
            Assert.NotNull(connectionString);
            Assert.NotEmpty(connectionString.ConnectionString);
        }

        #endregion

        #region Совместимость схемы БД

        [Fact]
        public void Schema_AllTablesHaveCorrectStructure()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Проверяем структуру таблицы Пользователи
                using (var command = new SQLiteCommand(
                    "PRAGMA table_info([Пользователи])", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        var columns = new System.Collections.Generic.List<string>();
                        while (reader.Read())
                        {
                            columns.Add(reader["name"].ToString() ?? "");
                        }

                        Assert.Contains("Id", columns);
                        Assert.Contains("Имя", columns);
                        Assert.Contains("Фамилия", columns);
                        Assert.Contains("Логин", columns);
                        Assert.Contains("Хеш_пароля", columns);
                        Assert.Contains("Email", columns);
                        Assert.Contains("RoleId", columns);
                    }
                }
            }
        }

        [Fact]
        public void Schema_AllIndexesExist()
        {
            var expectedIndexes = new[]
            {
                "IX_Users_RoleId",
                "IX_Users_ClassId",
                "IX_Schedule_ClassId",
                "IX_Grades_StudentSubject",
                "IX_Attendance_StudentDate"
            };

            foreach (var indexName in expectedIndexes)
            {
                var exists = TestHelpers.ExecuteScalar(
                    "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name=@name",
                    ("@name", indexName));
                Assert.True(Convert.ToInt32(exists) > 0, $"Индекс {indexName} не существует");
            }
        }

        #endregion
    }
}
