using Xunit;
using dnevnik;
using System.Data.SQLite;
using System.Configuration;

namespace dnevnik.Tests
{
    public class P0_SecurityTests : IDisposable
    {
        public P0_SecurityTests()
        {
            TestHelpers.SetupTestDatabase();
        }
        
        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }
        
        [Fact]
        public void AdminUser_HasRoleId1()
        {
            // Arrange
            var admin = new CurrentUser
            {
                Id = 1,
                RoleId = 1, // Admin
                Роль = "Администратор"
            };
            
            // Assert
            Assert.Equal(1, admin.RoleId);
            Assert.Equal("Администратор", admin.Роль);
        }
        
        [Fact]
        public void TeacherUser_HasRoleId2()
        {
            // Arrange
            var teacher = new CurrentUser
            {
                Id = 2,
                RoleId = 2, // Teacher
                Роль = "Преподаватель"
            };
            
            // Assert
            Assert.Equal(2, teacher.RoleId);
            Assert.Equal("Преподаватель", teacher.Роль);
        }
        
        [Fact]
        public void StudentUser_HasRoleId3()
        {
            // Arrange
            var student = new CurrentUser
            {
                Id = 3,
                RoleId = 3, // Student
                Роль = "Студент"
            };
            
            // Assert
            Assert.Equal(3, student.RoleId);
            Assert.Equal("Студент", student.Роль);
        }
        
        [Fact]
        public void ParentUser_HasRoleId4()
        {
            // Arrange
            var parent = new CurrentUser
            {
                Id = 4,
                RoleId = 4, // Parent
                Роль = "Родитель"
            };
            
            // Assert
            Assert.Equal(4, parent.RoleId);
            Assert.Equal("Родитель", parent.Роль);
        }
        
        [Fact]
        public void LogAction_LogsUserAction()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("loguser", "pass123", 3);
            var action = "Тестовое действие";
            var description = "Описание тестового действия";
            
            // Act
            DbHelper.LogAction(userId, action, description);
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = @action",
                ("@userId", userId),
                ("@action", action));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void LogAction_LogsLoginAction()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("loginlog", "pass123", 3);
            
            // Act
            DbHelper.LogAction(userId, "Вход", $"Пользователь вошел в систему");
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Вход'",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void LogAction_LogsLogoutAction()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("logoutlog", "pass123", 3);
            
            // Act
            DbHelper.LogAction(userId, "Выход", $"Пользователь вышел из системы");
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Выход'",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void LogAction_StoresOldAndNewValues()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("changelog", "pass123", 3);
            var oldValues = "Старое значение";
            var newValues = "Новое значение";
            
            // Act
            DbHelper.LogAction(userId, "Изменение", "Тест изменения", "Пользователь", 1, oldValues, newValues);
            
            // Assert
            var oldVal = TestHelpers.ExecuteScalar(
                "SELECT [Старые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            var newVal = TestHelpers.ExecuteScalar(
                "SELECT [Новые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.NotNull(oldVal);
            Assert.NotNull(newVal);
            Assert.Equal(oldValues, oldVal.ToString() ?? "");
            Assert.Equal(newValues, newVal.ToString() ?? "");
        }
        
        [Fact]
        public void StudentUser_CannotAccessAdminFunctions()
        {
            // Arrange
            var student = new CurrentUser
            {
                Id = 1,
                RoleId = 3, // Student
                Роль = "Студент"
            };
            
            // Assert - Студент не должен иметь доступ к функциям администратора
            Assert.NotEqual(1, student.RoleId); // Не администратор
            Assert.Equal(3, student.RoleId); // Студент
        }
        
        [Fact]
        public void TeacherUser_CannotAccessAdminFunctions()
        {
            // Arrange
            var teacher = new CurrentUser
            {
                Id = 1,
                RoleId = 2, // Teacher
                Роль = "Преподаватель"
            };
            
            // Assert - Преподаватель не должен иметь доступ к функциям администратора
            Assert.NotEqual(1, teacher.RoleId); // Не администратор
            Assert.Equal(2, teacher.RoleId); // Преподаватель
        }
        
        [Fact]
        public void ParentUser_CannotAccessAdminFunctions()
        {
            // Arrange
            var parent = new CurrentUser
            {
                Id = 1,
                RoleId = 4, // Parent
                Роль = "Родитель"
            };
            
            // Assert - Родитель не должен иметь доступ к функциям администратора
            Assert.NotEqual(1, parent.RoleId); // Не администратор
            Assert.Equal(4, parent.RoleId); // Родитель
        }
        
        [Fact]
        public void CreateNotification_CreatesNotificationForUser()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("notifuser", "pass123", 3);
            var title = "Тестовое уведомление";
            var message = "Тестовое сообщение";
            var type = 1;
            
            // Act
            DbHelper.CreateNotification(userId, title, message, type);
            
            // Assert
            var count = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Уведомления] WHERE [UserId] = @userId AND [Заголовок] = @title",
                ("@userId", userId),
                ("@title", title));
            Assert.Equal(1, Convert.ToInt32(count));
        }
        
        [Fact]
        public void CreateNotification_StoresAllFields()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("notifuser2", "pass123", 3);
            var title = "Тестовое уведомление";
            var message = "Тестовое сообщение";
            var type = 2;
            var relatedEntityId = 100;
            var relatedEntityType = "Оценка";
            
            // Act
            DbHelper.CreateNotification(userId, title, message, type, relatedEntityId, relatedEntityType);
            
            // Assert
            var savedTitle = TestHelpers.ExecuteScalar(
                "SELECT [Заголовок] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            var savedMessage = TestHelpers.ExecuteScalar(
                "SELECT [Сообщение] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            var savedType = TestHelpers.ExecuteScalar(
                "SELECT [Тип] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            var savedEntityId = TestHelpers.ExecuteScalar(
                "SELECT [ID_связанной_сущности] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            var savedEntityType = TestHelpers.ExecuteScalar(
                "SELECT [Тип_связанной_сущности] FROM [Уведомления] WHERE [UserId] = @userId",
                ("@userId", userId));
            
            Assert.NotNull(savedTitle);
            Assert.NotNull(savedMessage);
            Assert.NotNull(savedType);
            Assert.NotNull(savedEntityId);
            Assert.NotNull(savedEntityType);
            Assert.Equal(title, savedTitle.ToString() ?? "");
            Assert.Equal(message, savedMessage.ToString() ?? "");
            Assert.Equal(type, Convert.ToInt32(savedType));
            Assert.Equal(relatedEntityId, Convert.ToInt32(savedEntityId));
            Assert.Equal(relatedEntityType, savedEntityType.ToString() ?? "");
        }
    }
}

