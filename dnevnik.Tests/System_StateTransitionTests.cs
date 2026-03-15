using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Тестирование переходов состояний для критических модулей
    /// Покрытие: жизненный цикл пользователя, оценки, уведомления
    /// </summary>
    public class System_StateTransitionTests : IDisposable
    {
        public System_StateTransitionTests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region Жизненный цикл пользователя

        // Состояния: Создан -> Активен -> Деактивирован -> Активен -> Удален
        
        [Fact]
        public void UserLifecycle_Created_IsActive()
        {
            // Arrange & Act
            var userId = TestHelpers.CreateTestUser("lifecycle_user", "pass123", 3, null, true);

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            Assert.Equal(1, Convert.ToInt32(isActive));
        }

        [Fact]
        public void UserLifecycle_Active_CanDeactivate()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("deactivate_user", "pass123", 3, null, true);

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Пользователи] SET [Активен] = 0 WHERE [Id] = @id",
                ("@id", userId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        [Fact]
        public void UserLifecycle_Deactivated_CannotLogin()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("no_login_user", "pass123", 3, null, true);
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Пользователи] SET [Активен] = 0 WHERE [Id] = @id",
                ("@id", userId));

            // Act
            var user = DbHelper.AuthenticateUser("no_login_user", "pass123");

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public void UserLifecycle_Deactivated_CanReactivate()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("reactivate_user", "pass123", 3, null, true);
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Пользователи] SET [Активен] = 0 WHERE [Id] = @id",
                ("@id", userId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Пользователи] SET [Активен] = 1 WHERE [Id] = @id",
                ("@id", userId));

            // Assert
            var user = DbHelper.AuthenticateUser("reactivate_user", "pass123");
            Assert.NotNull(user);
        }

        [Fact]
        public void UserLifecycle_Active_CanDelete()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("delete_user", "pass123", 3);

            // Act
            TestHelpers.ExecuteNonQuery(
                "DELETE FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));

            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Пользователи] WHERE [Id] = @id",
                ("@id", userId));
            Assert.Equal(0, Convert.ToInt32(count));
        }

        #endregion

        #region Жизненный цикл оценки

        // Состояния: Создана -> Активна -> Изменена -> Деактивирована

        [Fact]
        public void GradeLifecycle_Created_IsActive()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("GradeLC", 2024);
            var subjectId = TestHelpers.CreateTestSubject("GradeLCSubject");
            var teacherId = TestHelpers.CreateTestUser("grade_lc_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("grade_lc_student", "pass123", 3, classId);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(1, Convert.ToInt32(isActive));
        }

        [Fact]
        public void GradeLifecycle_Active_CanModify()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("GradeModify", 2024);
            var subjectId = TestHelpers.CreateTestSubject("GradeModifySubject");
            var teacherId = TestHelpers.CreateTestUser("grade_mod_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("grade_mod_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 3, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Оценка] = 5, [Комментарий] = 'Исправлено' WHERE [StudentId] = @studentId",
                ("@studentId", studentId));

            // Assert
            var grade = TestHelpers.ExecuteScalar(
                "SELECT [Оценка] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            var comment = TestHelpers.ExecuteScalar(
                "SELECT [Комментарий] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(5, Convert.ToInt32(grade));
            Assert.Equal("Исправлено", comment?.ToString());
        }

        [Fact]
        public void GradeLifecycle_Active_CanDeactivate()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("GradeDeact", 2024);
            var subjectId = TestHelpers.CreateTestSubject("GradeDeactSubject");
            var teacherId = TestHelpers.CreateTestUser("grade_deact_teacher", "pass123", 2);
            var studentId = TestHelpers.CreateTestUser("grade_deact_student", "pass123", 3, classId);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Оценки] ([StudentId], [SubjectId], [TeacherId], [ClassId], [Оценка], [Дата_оценки])
                  VALUES (@studentId, @subjectId, @teacherId, @classId, 5, date('now'))",
                ("@studentId", studentId), ("@subjectId", subjectId), ("@teacherId", teacherId), ("@classId", classId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Оценки] SET [Активна] = 0 WHERE [StudentId] = @studentId",
                ("@studentId", studentId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Оценки] WHERE [StudentId] = @studentId",
                ("@studentId", studentId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Жизненный цикл уведомления

        // Состояния: Создано (Непрочитано) -> Прочитано

        [Fact]
        public void NotificationLifecycle_Created_IsUnread()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("notif_lc_user", "pass123", 3);

            // Act
            DbHelper.CreateNotification(userId, "Тест", "Тестовое уведомление", 1);

            // Assert
            var isRead = TestHelpers.ExecuteScalar(
                "SELECT [Прочитано] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(0, Convert.ToInt32(isRead));
        }

        [Fact]
        public void NotificationLifecycle_Unread_CanMarkAsRead()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("notif_read_user", "pass123", 3);
            DbHelper.CreateNotification(userId, "Тест", "Тестовое уведомление", 1);

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Уведомления] SET [Прочитано] = 1, [Дата_прочтения] = datetime('now') WHERE [UserId] = @userId",
                ("@userId", userId));

            // Assert
            var isRead = TestHelpers.ExecuteScalar(
                "SELECT [Прочитано] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            var readDate = TestHelpers.ExecuteScalar(
                "SELECT [Дата_прочтения] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(isRead));
            Assert.NotNull(readDate);
        }

        #endregion

        #region Жизненный цикл класса

        // Состояния: Создан -> Активен -> Деактивирован

        [Fact]
        public void ClassLifecycle_Created_IsActive()
        {
            // Act
            var classId = TestHelpers.CreateTestClass("ClassLC", 2024);

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Классы] WHERE [Id] = @id",
                ("@id", classId));
            Assert.Equal(1, Convert.ToInt32(isActive));
        }

        [Fact]
        public void ClassLifecycle_Active_CanDeactivate()
        {
            // Arrange
            var classId = TestHelpers.CreateTestClass("ClassDeact", 2024);

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Классы] SET [Активен] = 0 WHERE [Id] = @id",
                ("@id", classId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активен] FROM [Классы] WHERE [Id] = @id",
                ("@id", classId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Жизненный цикл связи родитель-ребенок

        // Состояния: Создана -> Активна -> Деактивирована

        [Fact]
        public void ParentChildLifecycle_Created_IsActive()
        {
            // Arrange
            var parentId = TestHelpers.CreateTestUser("pc_lc_parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("pc_lc_child", "pass123", 3);

            // Act
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", childId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            Assert.Equal(1, Convert.ToInt32(isActive));
        }

        [Fact]
        public void ParentChildLifecycle_Active_CanDeactivate()
        {
            // Arrange
            var parentId = TestHelpers.CreateTestUser("pc_deact_parent", "pass123", 4);
            var childId = TestHelpers.CreateTestUser("pc_deact_child", "pass123", 3);

            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Родители_Дети] ([ParentId], [ChildId], [Родство])
                  VALUES (@parentId, @childId, 'Родитель')",
                ("@parentId", parentId), ("@childId", childId));

            // Act
            TestHelpers.ExecuteNonQuery(
                "UPDATE [Родители_Дети] SET [Активна] = 0 WHERE [ParentId] = @parentId",
                ("@parentId", parentId));

            // Assert
            var isActive = TestHelpers.ExecuteScalar(
                "SELECT [Активна] FROM [Родители_Дети] WHERE [ParentId] = @parentId",
                ("@parentId", parentId));
            Assert.Equal(0, Convert.ToInt32(isActive));
        }

        #endregion

        #region Переходы состояний сессии пользователя

        // Состояния: Не авторизован -> Авторизован -> Вышел

        [Fact]
        public void SessionState_NotAuthenticated_CanLogin()
        {
            // Arrange
            TestHelpers.CreateTestUser("session_user", "pass123", 3);

            // Act
            var user = DbHelper.AuthenticateUser("session_user", "pass123");

            // Assert
            Assert.NotNull(user);
        }

        [Fact]
        public void SessionState_Authenticated_LastLoginUpdated()
        {
            // Arrange
            TestHelpers.CreateTestUser("login_time_user", "pass123", 3);

            // Act
            var user = DbHelper.AuthenticateUser("login_time_user", "pass123");

            // Assert
            var lastLogin = TestHelpers.ExecuteScalar(
                "SELECT [Последний_вход] FROM [Пользователи] WHERE [Логин] = 'login_time_user'");
            Assert.NotNull(lastLogin);
        }

        [Fact]
        public void SessionState_Authenticated_LogoutLogged()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("logout_user", "pass123", 3);
            DbHelper.AuthenticateUser("logout_user", "pass123");

            // Act
            DbHelper.LogAction(userId, "Выход", "Пользователь вышел из системы");

            // Assert
            var logCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Выход'",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(logCount));
        }

        #endregion
    }
}
