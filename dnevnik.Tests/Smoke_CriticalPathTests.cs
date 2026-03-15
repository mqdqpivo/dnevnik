using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Smoke-тестирование (дымовое тестирование)
    /// Быстрая проверка критических функций после каждой сборки
    /// Приоритет: P0 - критические пути, которые должны работать всегда
    /// </summary>
    [Collection("Smoke")]
    public class Smoke_CriticalPathTests : IDisposable
    {
        public Smoke_CriticalPathTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Smoke: База данных

        [Fact]
        public void Smoke_Database_CanConnect()
        {
            // Проверяем, что можем подключиться к БД
            var result = TestHelpers.ExecuteScalar("SELECT 1");
            Assert.Equal(1, Convert.ToInt32(result));
        }

        [Fact]
        public void Smoke_Database_AllTablesExist()
        {
            // Проверяем наличие всех критических таблиц
            var tables = new[] { "Роли", "Пользователи", "Классы", "Предметы", "Оценки", "Посещаемость" };
            
            foreach (var table in tables)
            {
                var exists = TestHelpers.ExecuteScalar(
                    "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@name",
                    ("@name", table));
                Assert.True(Convert.ToInt32(exists) > 0, $"Таблица {table} не существует");
            }
        }

        [Fact]
        public void Smoke_Database_RolesSeeded()
        {
            // Проверяем, что роли заполнены
            var roleCount = TestHelpers.ExecuteScalar("SELECT COUNT(*) FROM [Роли]");
            Assert.Equal(4, Convert.ToInt32(roleCount));
        }

        #endregion

        #region Smoke: Аутентификация

        [Fact]
        public void Smoke_Auth_CanCreateUser()
        {
            // Проверяем создание пользователя
            var userId = TestHelpers.CreateTestUser("smoke_user", "pass123", 3);
            Assert.True(userId > 0);
        }

        [Fact]
        public void Smoke_Auth_CanAuthenticate()
        {
            // Проверяем аутентификацию
            TestHelpers.CreateTestUser("smoke_auth", "pass123", 3);
            var user = DbHelper.AuthenticateUser("smoke_auth", "pass123");
            Assert.NotNull(user);
        }

        [Fact]
        public void Smoke_Auth_InvalidCredentialsRejected()
        {
            // Проверяем отклонение неверных данных
            var user = DbHelper.AuthenticateUser("nonexistent", "wrongpass");
            Assert.Null(user);
        }

        #endregion

        #region Smoke: Основные сущности

        [Fact]
        public void Smoke_Entity_CanCreateClass()
        {
            var classId = TestHelpers.CreateTestClass("SmokeКласс", 2024);
            Assert.True(classId > 0);
        }

        [Fact]
        public void Smoke_Entity_CanCreateSubject()
        {
            var subjectId = TestHelpers.CreateTestSubject("SmokeПредмет");
            Assert.True(subjectId > 0);
        }

        [Fact]
        public void Smoke_Entity_CanCreateGrade()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("SmokeGradeClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("SmokeGradeSubject");
            var teacherId = TestHelpers.CreateTestUser("smoke_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("smoke_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Smoke_Entity_CanCreateAttendance()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("SmokeAttendClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("SmokeAttendSubject");
            var teacherId = TestHelpers.CreateTestUser("smoke_attend_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("smoke_attend_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Посещаемость] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Статус], [Дата])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 1, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Посещаемость] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Smoke: Уведомления и журнал

        [Fact]
        public void Smoke_Notification_CanCreate()
        {
            var userId = TestHelpers.CreateTestUser("smoke_notif_user", "pass123", 3);
            DbHelper.CreateNotification(userId, "Smoke Test", "Тестовое уведомление", 1);

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Smoke_AuditLog_CanLog()
        {
            var userId = TestHelpers.CreateTestUser("smoke_log_user", "pass123", 1);
            DbHelper.LogAction(userId, "Smoke Test", "Тестовое действие");

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Smoke: Связи между сущностями

        [Fact]
        public void Smoke_Relation_TeacherSubject()
        {
            var subjectId = TestHelpers.CreateTestSubject("SmokeRelSubject");
            var teacherId = TestHelpers.CreateTestUser("smoke_rel_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Предметы_Преподаватели] ([SubjectId], [TeacherId])
                  VALUES (@subjectId, @teacherId)",
                ("@subjectId", subjectId), ("@teacherId", teacherId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Предметы_Преподаватели] WHERE [TeacherId] = @teacherId",
                ("@teacherId", teacherId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Smoke_Relation_ParentChild()
        {
            var parentId = TestHelpers.CreateTestUser("smoke_parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("smoke_child", "pass123", 3);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", childId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        [Fact]
        public void Smoke_Relation_Schedule()
        {
            var classId = TestHelpers.CreateTestClass("SmokeScheduleClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("SmokeScheduleSubject");
            var teacherId = TestHelpers.CreateTestUser("smoke_schedule_teacher", "pass123", 2);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Расписание] ([ClassId], [SubjectId], [TeacherId], [День_недели], [Время_начала], [Время_окончания])
                  VALUES (@classId, @subjectId, @teacherId, 1, '08:00', '08:45')",
                ("@classId", classId), ("@subjectId", subjectId), ("@teacherId", teacherId));

            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Расписание] WHERE [ClassId] = @classId",
                ("@classId", classId));
            Assert.Equal(1, Convert.ToInt32(count));
        }

        #endregion

        #region Smoke: Критические ограничения

        [Fact]
        public void Smoke_Constraint_GradeRange()
        {
            // Проверяем, что оценки ограничены диапазоном 2-5
            var classId = TestHelpers.CreateTestClass("SmokeConstraintClass", 2024);
            var subjectId = TestHelpers.CreateTestSubject("SmokeConstraintSubject");
            var teacherId = TestHelpers.CreateTestUser("smoke_constraint_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("smoke_constraint_student", "pass123", 3, classId);

            // Валидные оценки должны проходить
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 2, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(2, Convert.ToInt32(grade));
        }

        [Fact]
        public void Smoke_Constraint_UniqueLogin()
        {
            // Проверяем уникальность логина
            TestHelpers.CreateTestUser("unique_smoke_user", "pass123", 3);

            Assert.Throws<System.Data.SQLite.SQLiteException>(() =>
            {
                TestHelpers.CreateTestUser("unique_smoke_user", "pass456", 3);
            });
        }

        #endregion
    }
}
