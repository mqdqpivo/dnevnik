using Xunit;
using dnevnik;
using System.Data.SQLite;
using System.Configuration;

namespace dnevnik.Tests
{
    public class P0_CriticalOperationsTests : IDisposable
    {
        public P0_CriticalOperationsTests()
        {
            TestHelpers.SetupTestDatabase();
        }
        
        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }
        
        [Fact]
        public void CreateUser_AdminCanCreateUser()
        {
            // Arrange
            var login = "newuser";
            var password = "newpass123";
            var email = "newuser@test.ru";
            var connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            
            // Act
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                var hash = BCrypt.Net.BCrypt.HashPassword(password);
                var query = @"
                    INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                    VALUES ('New', 'User', @login, @hash, @email, 3, 1)
                ";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@hash", hash);
                    command.Parameters.AddWithValue("@email", email);
                    command.ExecuteNonQuery();
                }
            }
            
            // Assert
            var user = DbHelper.AuthenticateUser(login, password);
            Assert.NotNull(user);
            Assert.Equal(login, user.Логин);
        }
        
        [Fact]
        public void DeleteUser_CascadesToRelatedData()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            // Создаем оценку
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId));
            
            // Создаем посещаемость
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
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
            var attendanceCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            
            Assert.Equal(0, Convert.ToInt32(gradeCount));
            Assert.Equal(0, Convert.ToInt32(attendanceCount));
        }
        
        [Fact]
        public void CreateClass_AdminCanCreateClass()
        {
            // Arrange
            var className = "10А";
            var year = 2024;
            
            // Act
            var classId = TestHelpers.CreateTestClass(className, year);
            
            // Assert
            Assert.True(classId > 0);
            var name = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Классы] WHERE [Id] = @classId",
                ("@classId", classId));
            Assert.NotNull(name);
            Assert.Equal(className, name.ToString() ?? "");
        }
        
        [Fact]
        public void DeleteClass_WithStudents_ShouldFailOrCascade()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("TestClass", 2024);
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3, classId);
            
            // Act & Assert - Удаление класса с учениками должно быть заблокировано или каскадно
            // В зависимости от реализации, это может быть либо исключение, либо каскадное удаление
            try
            {
                TestHelpers.ExecuteNonQuery("DELETE FROM [Классы] WHERE [Id] = @classId", ("@classId", classId));
                
                // Если удаление прошло, проверяем каскадное удаление
                var studentClassId = TestHelpers.ExecuteScalar(
                    "SELECT [ClassId] FROM [Пользователи] WHERE [Id] = @studentId",
                    ("@studentId", studentId));
                Assert.Null(studentClassId);
            }
            catch (SQLiteException)
            {
                // Если удаление заблокировано, это тоже нормально
                var classExists = TestHelpers.ExecuteScalar(
                    "SELECT COUNT(*) FROM [Классы] WHERE [Id] = @classId",
                    ("@classId", classId));
                Assert.Equal(1, Convert.ToInt32(classExists));
            }
        }
        
        [Fact]
        public void CreateSubject_AdminCanCreateSubject()
        {
            // Arrange
            var subjectName = "Физика";
            
            // Act
            var subjectId = TestHelpers.CreateTestSubject(subjectName);
            
            // Assert
            Assert.True(subjectId > 0);
            var name = TestHelpers.ExecuteScalar(
                "SELECT [Название] FROM [Предметы] WHERE [Id] = @subjectId",
                ("@subjectId", subjectId));
            Assert.NotNull(name);
            Assert.Equal(subjectName, name.ToString() ?? "");
        }
        
        [Fact]
        public void LinkTeacherToSubject_CreatesRelationship()
        {
            // Arrange
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                @"SELECT COUNT(*) FROM [Предметы_Преподаватели] 
                  WHERE [SubjectId] = @subjectId AND [TeacherId] = @teacherId",
                ("@subjectId", subjectId),
                ("@teacherId", teacherId));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void CreateGrade_ValidGradeRange_2_To_5()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            // Act & Assert - Проверяем все валидные оценки
            for (int grade = 2; grade <= 5; grade++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId),
                    ("@grade", grade));
                
                // Удаляем для следующей итерации
                TestHelpers.ExecuteNonQuery(
                    "DELETE FROM [Оценки] WHERE [StudentId] = @studentId AND [Оценка] = @grade",
                    ("@studentId", studentId),
                    ("@grade", grade));
            }
        }
        
        [Fact]
        public void CreateAttendance_ValidStatus_1_To_3()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            
            // Act & Assert - Проверяем все валидные статусы
            for (int status = 1; status <= 3; status++)
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                      VALUES (@studentId, @subjectId, @teacherId, @classId, @status, date('now'))",
                    ("@studentId", studentId),
                    ("@subjectId", subjectId),
                    ("@teacherId", teacherId),
                    ("@classId", classId),
                    ("@status", status));
                
                // Удаляем для следующей итерации
                TestHelpers.ExecuteNonQuery(
                    "DELETE FROM [Посещаемость] WHERE [StudentId] = @studentId AND [Статус] = @status",
                    ("@studentId", studentId),
                    ("@status", status));
            }
        }
        
        [Fact]
        public void CreateGrade_WithAllFields()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            var grade = 5;
            var gradeType = "Контрольная";
            var comment = "Отлично!";
            
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Тип_оценки], [Дата_оценки], [Комментарий])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, @grade, @type, date('now'), @comment)",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId),
                ("@grade", grade),
                ("@type", gradeType),
                ("@comment", comment));
            
            // Assert
            var savedGrade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            var savedType = TestHelpers.ExecuteScalar(
                "SELECT [Тип_оценки] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            var savedComment = TestHelpers.ExecuteScalar(
                "SELECT [Комментарий] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            
            Assert.NotNull(savedGrade);
            Assert.NotNull(savedType);
            Assert.NotNull(savedComment);
            Assert.Equal(grade, Convert.ToInt32(savedGrade));
            Assert.Equal(gradeType, savedType.ToString() ?? "");
            Assert.Equal(comment, savedComment.ToString() ?? "");
        }
        
        [Fact]
        public void CreateAttendance_WithReason()
        {
            // Arrange
            var studentId = TestHelpers.CreateTestUser("student", "pass123", 3);
            var subjectId = TestHelpers.CreateTestSubject("Математика");
            var teacherId = TestHelpers.CreateTestUser("teacher", "pass123", 2);
            var classId = TestHelpers.CreateTestClass("1А", 2024);
            var status = 2; // Отсутствовал
            var reason = "Болезнь";
            
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Причина], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, @status, @reason, date('now'))",
                ("@studentId", studentId),
                ("@subjectId", subjectId),
                ("@teacherId", teacherId),
                ("@classId", classId),
                ("@status", status),
                ("@reason", reason));
            
            // Assert
            var savedStatus = TestHelpers.ExecuteScalar(
                "SELECT [Статус] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            var savedReason = TestHelpers.ExecuteScalar(
                "SELECT [Причина] FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            
            Assert.NotNull(savedStatus);
            Assert.NotNull(savedReason);
            Assert.Equal(status, Convert.ToInt32(savedStatus));
            Assert.Equal(reason, savedReason.ToString() ?? "");
        }
        
        [Fact]
        public void LinkParentToChild_CreatesRelationship()
        {
            // Arrange
            var parentId = TestHelpers.CreateTestUser("parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("child", "pass123", 3);
            var relationship = "Родитель";
            
            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, @relationship)",
                ("@parentId", parentId),
                ("@childId", childId),
                ("@relationship", relationship));
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                @"SELECT COUNT(*) FROM [Родители_Дети] 
                  WHERE [ParentId] = @parentId AND [ChildId] = @childId",
                ("@parentId", parentId),
                ("@childId", childId));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void LinkParentToChild_UniqueConstraint()
        {
            // Arrange
            var parentId = TestHelpers.CreateTestUser("parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("child", "pass123", 3);
            
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId),
                ("@childId", childId));
            
            // Act & Assert
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                      VALUES (@parentId, @childId, 'Родитель')",
                    ("@parentId", parentId),
                    ("@childId", childId));
            });
        }
    }
}

