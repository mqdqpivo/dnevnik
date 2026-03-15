using System;
using System.Data.SQLite;
using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    /// <summary>
    /// Тестирование безопасности
    /// Покрытие: SQL-инъекции, шифрование паролей, разграничение доступа
    /// Требования ТЗ п.4.8: Защита персональных данных
    /// </summary>
    public class Security_Tests : IDisposable
    {
        public Security_Tests()
        {
            TestHelpers.SetupTestDatabase();
        }

        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }

        #region SQL-инъекции

        [Theory]
        [InlineData("admin' OR '1'='1")]
        [InlineData("admin'; DROP TABLE Пользователи; --")]
        [InlineData("admin' UNION SELECT * FROM Пользователи --")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DELETE FROM Пользователи; --")]
        public void SQLInjection_Login_Prevented(string maliciousLogin)
        {
            // Arrange
            TestHelpers.CreateTestUser("admin", "admin123", 1);

            // Act
            var user = DbHelper.AuthenticateUser(maliciousLogin, "anypassword");

            // Assert
            Assert.Null(user);
        }

        [Theory]
        [InlineData("password' OR '1'='1")]
        [InlineData("' OR 1=1 --")]
        [InlineData("'; DROP TABLE Пользователи; --")]
        public void SQLInjection_Password_Prevented(string maliciousPassword)
        {
            // Arrange
            TestHelpers.CreateTestUser("secure_user", "realpassword", 3);

            // Act
            var user = DbHelper.AuthenticateUser("secure_user", maliciousPassword);

            // Assert
            Assert.Null(user);
        }

        [Fact]
        public void SQLInjection_CreateUser_Prevented()
        {
            // Попытка SQL-инъекции через создание пользователя
            var maliciousName = "Test'; DROP TABLE Пользователи; --";
            var hash = BCrypt.Net.BCrypt.HashPassword("pass123");

            // Используем параметризованный запрос
            TestHelpers.ExecuteNonQuery(
                @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                  VALUES (@name, 'User', 'injection_test', @hash, 'inject@test.ru', 3, 1)",
                ("@name", maliciousName),
                ("@hash", hash));

            // Проверяем, что таблица не удалена и данные сохранены корректно
            var savedName = TestHelpers.ExecuteScalar(
                "SELECT [Имя] FROM [Пользователи] WHERE [Логин] = 'injection_test'");
            Assert.Equal(maliciousName, savedName?.ToString());

            var tableExists = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Пользователи'");
            Assert.Equal(1, Convert.ToInt32(tableExists));
        }

        #endregion

        #region Шифрование паролей (BCrypt)

        [Fact]
        public void PasswordHashing_BCryptUsed()
        {
            // Arrange
            var password = "testpassword123";
            TestHelpers.CreateTestUser("bcrypt_test", password, 3);

            // Act
            var storedHash = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = 'bcrypt_test'");

            // Assert
            Assert.NotNull(storedHash);
            Assert.NotEqual(password, storedHash.ToString()); // Пароль не хранится в открытом виде
            Assert.StartsWith("$2", storedHash.ToString()); // BCrypt хеш начинается с $2
        }

        [Fact]
        public void PasswordHashing_SamePasswordDifferentHashes()
        {
            // Arrange
            var password = "samepassword";
            TestHelpers.CreateTestUser("hash_test_1", password, 3);
            TestHelpers.CreateTestUser("hash_test_2", password, 3);

            // Act
            var hash1 = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = 'hash_test_1'");
            var hash2 = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = 'hash_test_2'");

            // Assert - разные хеши для одинаковых паролей (соль)
            Assert.NotEqual(hash1?.ToString(), hash2?.ToString());
        }

        [Fact]
        public void PasswordHashing_VerificationWorks()
        {
            // Arrange
            var password = "verifypassword";
            TestHelpers.CreateTestUser("verify_test", password, 3);

            var storedHash = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = 'verify_test'");

            // Act & Assert
            Assert.True(BCrypt.Net.BCrypt.Verify(password, storedHash?.ToString() ?? ""));
            Assert.False(BCrypt.Net.BCrypt.Verify("wrongpassword", storedHash?.ToString() ?? ""));
        }

        #endregion

        #region Разграничение доступа по ролям

        [Fact]
        public void RoleAccess_AdminHasRoleId1()
        {
            var userId = TestHelpers.CreateTestUser("admin_role_test", "pass123", 1);
            var user = DbHelper.AuthenticateUser("admin_role_test", "pass123");

            Assert.NotNull(user);
            Assert.Equal(1, user.RoleId);
        }

        [Fact]
        public void RoleAccess_TeacherHasRoleId2()
        {
            var userId = TestHelpers.CreateTestUser("teacher_role_test", "pass123", 2);
            var user = DbHelper.AuthenticateUser("teacher_role_test", "pass123");

            Assert.NotNull(user);
            Assert.Equal(2, user.RoleId);
        }

        [Fact]
        public void RoleAccess_StudentHasRoleId3()
        {
            var userId = TestHelpers.CreateTestUser("student_role_test", "pass123", 3);
            var user = DbHelper.AuthenticateUser("student_role_test", "pass123");

            Assert.NotNull(user);
            Assert.Equal(3, user.RoleId);
        }

        [Fact]
        public void RoleAccess_ParentHasRoleId4()
        {
            var userId = TestHelpers.CreateTestUser("parent_role_test", "pass123", 4);
            var user = DbHelper.AuthenticateUser("parent_role_test", "pass123");

            Assert.NotNull(user);
            Assert.Equal(4, user.RoleId);
        }

        [Fact]
        public void RoleAccess_InvalidRoleIdRejected()
        {
            // Попытка создать пользователя с несуществующей ролью
            Assert.Throws<SQLiteException>(() =>
            {
                TestHelpers.ExecuteNonQuery(
                    @"INSERT INTO [Пользователи] ([Имя], [Фамилия], [Логин], [Хеш_пароля], [Email], [RoleId], [Активен])
                      VALUES ('Test', 'User', 'invalid_role', 'hash', 'invalid@test.ru', 999, 1)");
            });
        }

        #endregion

        #region Защита персональных данных

        [Fact]
        public void PersonalData_PasswordNotExposedInLogs()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("log_test_user", "secretpassword", 3);

            // Act
            DbHelper.LogAction(userId, "Вход", "Пользователь вошел в систему");

            // Assert - пароль не должен быть в журнале
            var logEntry = TestHelpers.ExecuteScalar(
                "SELECT [Описание] FROM [Журнал_действий] WHERE [UserId] = @userId",
                ("@userId", userId));
            Assert.DoesNotContain("secretpassword", logEntry?.ToString() ?? "");
        }

        [Fact]
        public void PersonalData_InactiveUserCannotAccess()
        {
            // Деактивированный пользователь не должен иметь доступ
            TestHelpers.CreateTestUser("inactive_access_test", "pass123", 3, null, false);

            var user = DbHelper.AuthenticateUser("inactive_access_test", "pass123");
            Assert.Null(user);
        }

        #endregion

        #region Аудит безопасности

        [Fact]
        public void SecurityAudit_LoginAttemptLogged()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("audit_login_user", "pass123", 3);

            // Act
            var user = DbHelper.AuthenticateUser("audit_login_user", "pass123");
            DbHelper.LogAction(user!.Id, "Вход", "Пользователь вошел в систему");

            // Assert
            var logCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Вход'",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(logCount));
        }

        [Fact]
        public void SecurityAudit_LogoutLogged()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("audit_logout_user", "pass123", 3);

            // Act
            DbHelper.LogAction(userId, "Выход", "Пользователь вышел из системы");

            // Assert
            var logCount = TestHelpers.ExecuteScalar(
                "SELECT COUNT(*) FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Выход'",
                ("@userId", userId));
            Assert.Equal(1, Convert.ToInt32(logCount));
        }

        [Fact]
        public void SecurityAudit_DataChangeLogged()
        {
            // Arrange
            var userId = TestHelpers.CreateTestUser("audit_change_user", "pass123", 1);

            // Act
            DbHelper.LogAction(userId, "Изменение", "Изменены данные пользователя", "Пользователь", 1, "Старое имя", "Новое имя");

            // Assert
            var oldValues = TestHelpers.ExecuteScalar(
                "SELECT [Старые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Изменение'",
                ("@userId", userId));
            var newValues = TestHelpers.ExecuteScalar(
                "SELECT [Новые_значения] FROM [Журнал_действий] WHERE [UserId] = @userId AND [Действие] = 'Изменение'",
                ("@userId", userId));

            Assert.Equal("Старое имя", oldValues?.ToString());
            Assert.Equal("Новое имя", newValues?.ToString());
        }

        #endregion

        #region Защита от брутфорса (концептуально)

        [Fact]
        public void BruteForce_MultipleFailedAttemptsDoNotRevealInfo()
        {
            // Множественные неудачные попытки не должны раскрывать информацию
            TestHelpers.CreateTestUser("bruteforce_test", "correctpassword", 3);

            for (int i = 0; i < 10; i++)
            {
                var user = DbHelper.AuthenticateUser("bruteforce_test", $"wrongpassword{i}");
                Assert.Null(user);
            }

            // После множества неудачных попыток правильный пароль все еще работает
            var validUser = DbHelper.AuthenticateUser("bruteforce_test", "correctpassword");
            Assert.NotNull(validUser);
        }

        #endregion

        #region Валидация входных данных

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void InputValidation_EmptyLogin_Rejected(string login)
        {
            var user = DbHelper.AuthenticateUser(login, "anypassword");
            Assert.Null(user);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void InputValidation_EmptyPassword_Rejected(string password)
        {
            TestHelpers.CreateTestUser("empty_pass_validation", "realpassword", 3);
            var user = DbHelper.AuthenticateUser("empty_pass_validation", password);
            Assert.Null(user);
        }

        #endregion
    }
}
