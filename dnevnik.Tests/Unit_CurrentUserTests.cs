using System;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Модульные тесты для модели CurrentUser (белый ящик)
    /// Покрытие: свойства, вычисляемые поля
    /// </summary>
    public class Unit_CurrentUserTests
    {
        #region Свойство ПолноеИмя

        [Fact]
        public void ПолноеИмя_AllFieldsFilled_ReturnsCorrectFormat()
        {
            // Arrange
            var user = new CurrentUser
            {
                Имя = "Иван",
                Фамилия = "Иванов",
                Отчество = "Иванович"
            };

            // Act
            var fullName = user.ПолноеИмя;

            // Assert
            Assert.Equal("Иванов Иван Иванович", fullName);
        }

        [Fact]
        public void ПолноеИмя_WithoutMiddleName_ReturnsCorrectFormat()
        {
            // Arrange
            var user = new CurrentUser
            {
                Имя = "Иван",
                Фамилия = "Иванов",
                Отчество = ""
            };

            // Act
            var fullName = user.ПолноеИмя;

            // Assert
            Assert.Equal("Иванов Иван", fullName);
        }

        [Fact]
        public void ПолноеИмя_OnlyFirstName_ReturnsCorrectFormat()
        {
            // Arrange
            var user = new CurrentUser
            {
                Имя = "Иван",
                Фамилия = "",
                Отчество = ""
            };

            // Act
            var fullName = user.ПолноеИмя;

            // Assert
            Assert.Equal("Иван", fullName);
        }

        #endregion

        #region Свойство КраткоеИмя

        [Fact]
        public void КраткоеИмя_AllFieldsFilled_ReturnsCorrectFormat()
        {
            // Arrange
            var user = new CurrentUser
            {
                Имя = "Иван",
                Фамилия = "Иванов"
            };

            // Act
            var shortName = user.КраткоеИмя;

            // Assert
            Assert.Equal("Иван Иванов", shortName);
        }

        #endregion

        #region Роли пользователей

        [Theory]
        [InlineData(1, "Администратор")]
        [InlineData(2, "Преподаватель")]
        [InlineData(3, "Студент")]
        [InlineData(4, "Родитель")]
        public void RoleId_CorrectRoleAssignment(int roleId, string roleName)
        {
            // Arrange
            var user = new CurrentUser
            {
                RoleId = roleId,
                Роль = roleName
            };

            // Assert
            Assert.Equal(roleId, user.RoleId);
            Assert.Equal(roleName, user.Роль);
        }

        #endregion

        #region Класс пользователя

        [Fact]
        public void ClassId_StudentWithClass_ReturnsClassId()
        {
            // Arrange
            var user = new CurrentUser
            {
                RoleId = 3,
                ClassId = 5,
                Класс = "5А"
            };

            // Assert
            Assert.Equal(5, user.ClassId);
            Assert.Equal("5А", user.Класс);
        }

        [Fact]
        public void ClassId_TeacherWithoutClass_ReturnsNull()
        {
            // Arrange
            var user = new CurrentUser
            {
                RoleId = 2,
                ClassId = null,
                Класс = ""
            };

            // Assert
            Assert.Null(user.ClassId);
            Assert.Equal("", user.Класс);
        }

        #endregion

        #region Активность пользователя

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Активен_CorrectValue(bool isActive)
        {
            // Arrange
            var user = new CurrentUser
            {
                Активен = isActive
            };

            // Assert
            Assert.Equal(isActive, user.Активен);
        }

        #endregion

        #region Контактные данные

        [Fact]
        public void Email_ValidEmail_Stored()
        {
            // Arrange
            var user = new CurrentUser
            {
                Email = "test@school.ru"
            };

            // Assert
            Assert.Equal("test@school.ru", user.Email);
        }

        [Fact]
        public void Телефон_ValidPhone_Stored()
        {
            // Arrange
            var user = new CurrentUser
            {
                Телефон = "+7(495)123-45-67"
            };

            // Assert
            Assert.Equal("+7(495)123-45-67", user.Телефон);
        }

        #endregion

        #region Идентификатор пользователя

        [Theory]
        [InlineData(1)]
        [InlineData(100)]
        [InlineData(9999)]
        public void Id_ValidId_Stored(int id)
        {
            // Arrange
            var user = new CurrentUser
            {
                Id = id
            };

            // Assert
            Assert.Equal(id, user.Id);
        }

        #endregion

        #region Логин пользователя

        [Theory]
        [InlineData("admin")]
        [InlineData("teacher_1")]
        [InlineData("student_1_01")]
        [InlineData("parent_1_01")]
        public void Логин_ValidLogin_Stored(string login)
        {
            // Arrange
            var user = new CurrentUser
            {
                Логин = login
            };

            // Assert
            Assert.Equal(login, user.Логин);
        }

        #endregion

        #region Полная инициализация

        [Fact]
        public void CurrentUser_FullInitialization_AllPropertiesSet()
        {
            // Arrange & Act
            var user = new CurrentUser
            {
                Id = 1,
                Имя = "Иван",
                Фамилия = "Иванов",
                Отчество = "Иванович",
                Логин = "ivanov",
                Email = "ivanov@school.ru",
                Телефон = "+7(495)123-45-67",
                RoleId = 3,
                Роль = "Студент",
                ClassId = 5,
                Класс = "5А",
                Активен = true
            };

            // Assert
            Assert.Equal(1, user.Id);
            Assert.Equal("Иван", user.Имя);
            Assert.Equal("Иванов", user.Фамилия);
            Assert.Equal("Иванович", user.Отчество);
            Assert.Equal("ivanov", user.Логин);
            Assert.Equal("ivanov@school.ru", user.Email);
            Assert.Equal("+7(495)123-45-67", user.Телефон);
            Assert.Equal(3, user.RoleId);
            Assert.Equal("Студент", user.Роль);
            Assert.Equal(5, user.ClassId);
            Assert.Equal("5А", user.Класс);
            Assert.True(user.Активен);
            Assert.Equal("Иванов Иван Иванович", user.ПолноеИмя);
            Assert.Equal("Иван Иванов", user.КраткоеИмя);
        }

        #endregion
    }
}
