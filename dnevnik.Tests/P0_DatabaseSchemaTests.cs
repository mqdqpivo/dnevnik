using Xunit;
using dnevnik;
using System.Data.SQLite;
using System.Configuration;

namespace dnevnik.Tests
{
    public class P0_DatabaseSchemaTests : IDisposable
    {
        public P0_DatabaseSchemaTests()
        {
            TestHelpers.SetupTestDatabase();
        }
        
        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }
        
        [Fact]
        public void CreateDatabase_CreatesAllRequiredTables()
        {
            // Arrange
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            var expectedTables = new[]
            {
                "Роли", "Классы", "Предметы", "Пользователи",
                "Предметы_Преподаватели", "Расписание", "Оценки",
                "Посещаемость", "Уведомления", "Родители_Дети",
                "Журнал_действий", "Резервные_копии", "Отчеты"
            };
            
            // Act
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                // Assert
                foreach (var tableName in expectedTables)
                {
                    var query = "SELECT name FROM sqlite_master WHERE type='table' AND name=@name";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", tableName);
                        var result = command.ExecuteScalar();
                        Assert.NotNull(result);
                        Assert.Equal(tableName, result?.ToString() ?? "");
                    }
                }
            }
        }
        
        [Fact]
        public void Database_ForeignKeysEnabled()
        {
            // Arrange & Act
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand("PRAGMA foreign_keys", connection))
                {
                    var result = command.ExecuteScalar();
                    
                    // Assert
                    Assert.Equal(1, Convert.ToInt32(result));
                }
            }
        }
        
        [Fact]
        public void Database_IndexesCreated()
        {
            // Arrange
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            var expectedIndexes = new[]
            {
                "IX_Users_RoleId",
                "IX_Users_ClassId",
                "IX_Schedule_ClassId",
                "IX_Schedule_SubjectId",
                "IX_Schedule_TeacherId",
                "IX_Grades_StudentSubject",
                "IX_Attendance_StudentDate",
                "IX_Notifications_User"
            };
            
            // Act
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                // Assert
                foreach (var indexName in expectedIndexes)
                {
                    var query = "SELECT name FROM sqlite_master WHERE type='index' AND name=@name";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@name", indexName);
                        var result = command.ExecuteScalar();
                        Assert.NotNull(result);
                    }
                }
            }
        }
        
        [Fact]
        public void UsersTable_UniqueLoginConstraint()
        {
            // Arrange
            var login = "uniquelogin";
            TestHelpers.CreateTestUser(login, "pass123", 3);
            
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestUser(login, "pass456", 3);
            });
        }
        
        [Fact]
        public void UsersTable_UniqueEmailConstraint()
        {
            // Arrange
            var login1 = "user1";
            var login2 = "user2";
            var email = "same@test.ru";
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                  VALUES ('Test', 'User1', @login1, @hash, @email, 3, 1)",
                ("@login1", login1),
                ("@hash", BCrypt.Net.BCrypt.HashPassword("pass123")),
                ("@email", email));
            
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                      VALUES ('Test', 'User2', @login2, @hash, @email, 3, 1)",
                    ("@login2", login2),
                    ("@hash", BCrypt.Net.BCrypt.HashPassword("pass456")),
                    ("@email", email));
            });
        }
        
        [Fact]
        public void ClassesTable_UniqueNameConstraint()
        {
            // Arrange
            TestHelpers.CreateTestClass("1А", 2024);
            
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestClass("1А", 2024);
            });
        }
        
        [Fact]
        public void SubjectsTable_UniqueNameConstraint()
        {
            // Arrange
            TestHelpers.CreateTestSubject("Математика");
            
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.CreateTestSubject("Математика");
            });
        }
        
        [Fact]
        public void UsersTable_ForeignKeyToRoles_CascadeOnDelete()
        {
            // Arrange
            var roleId = 3; // Student role
            var userId = TestHelpers.CreateTestUser("fkuser", "pass123", roleId);
            
            // Act & Assert - Попытка удалить роль должна быть заблокирована
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery("DELETE FROM [Роли] WHERE [Id] = @roleId", ("@roleId", roleId));
            });
        }
        
        [Fact]
        public void UsersTable_ForeignKeyToClasses_SetNullOnDelete()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("TestClass", 2024);
            var userId = TestHelpers.CreateTestUser("classuser", "pass123", 3, classId);
            
            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Классы] WHERE [Id] = @classId", ("@classId", classId));
            
            // Assert
            var userClassId = TestHelpers.ExecuteScalar(
                "SELECT [ClassId] FROM [Пользователи] WHERE [Id] = @userId",
                ("@userId", userId));
            Assert.Null(userClassId);
        }
        
        [Fact]
        public void GradesTable_CheckConstraint_ValidGradeRange()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            // Act & Assert - Оценка должна быть от 2 до 5
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId));
            });
            
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, 6, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId));
            });
        }
        
        [Fact]
        public void AttendanceTable_CheckConstraint_ValidStatus()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            // Act & Assert - Статус должен быть 1, 2 или 3
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, 0, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId));
            });
            
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, 4, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId));
            });
        }
        
        [Fact]
        public void ScheduleTable_CheckConstraint_ValidDayOfWeek()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            
            // Act & Assert - День недели должен быть от 1 до 7
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                      VALUES (@classId, @subjectId, @teacherId, 0, '08:00', '08:45')",
                    ("@classId", classId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId));
            });
            
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                      VALUES (@classId, @subjectId, @teacherId, 8, '08:00', '08:45')",
                    ("@classId", classId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId));
            });
        }
        
        [Fact]
        public void GradesTable_CascadeDelete_WhenStudentDeleted()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));
            
            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Пользователи] WHERE [Id] = @studentId", ("@studentId", studentId));
            
            // Assert
            var gradeCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(0, Convert.ToInt32(gradeCount));
        }
        
        [Fact]
        public void ScheduleTable_CascadeDelete_WhenClassDeleted()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("TestClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", classId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));
            
            // Act
            TestHelpers.ExecuteNonQuery("DELETE FROM [Классы] WHERE [Id] = @classId", ("@classId", classId));
            
            // Assert
            var scheduleCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.Equal(0, Convert.ToInt32(scheduleCount));
        }
    }
}

