using Xunit;
using dnevnik;

namespace dnevnik.Tests
{
    public class P0_AuthenticationTests : IDisposable
    {
        public P0_AuthenticationTests()
        {
            TestHelpers.SetupTestDatabase();
        }
        
        public void Dispose()
        {
            TestHelpers.CleanupTestDatabase();
        }
        
        [Fact]
        public void AuthenticateUser_ValidCredentials_ReturnsUser()
        {
            // Arrange
            var login = "testuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3); // RoleId 3 = Student
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.NotNull(user);
            Assert.Equal(login, user.Логин);
            Assert.Equal(3, user.RoleId);
        }
        
        [Fact]
        public void AuthenticateUser_InvalidLogin_ReturnsNull()
        {
            // Arrange
            var login = "nonexistent";
            var password = "testpass123";
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_InvalidPassword_ReturnsNull()
        {
            // Arrange
            var login = "testuser";
            var password = "correctpass";
            var wrongPassword = "wrongpass";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user = DbHelper.AuthenticateUser(login, wrongPassword);
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_InactiveUser_ReturnsNull()
        {
            // Arrange
            var login = "inactiveuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3, null, false); // active = false
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_PasswordHashedWithBCrypt_VerifiesCorrectly()
        {
            // Arrange
            var login = "bcyrptuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.NotNull(user);
            // Проверяем, что пароль действительно хеширован BCrypt
            var hash = TestHelpers.ExecuteScalar(
                "SELECT [Хеш_пароля] FROM [Пользователи] WHERE [Логин] = @login",
                ("@login", login));
            Assert.NotNull(hash);
            Assert.True(BCrypt.Net.BCrypt.Verify(password, hash.ToString() ?? ""));
        }
        
        [Fact]
        public void AuthenticateUser_UpdatesLastLoginTime()
        {
            // Arrange
            var login = "loginuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.NotNull(user);
            var lastLogin = TestHelpers.ExecuteScalar(
                "SELECT [Последний_вход] FROM [Пользователи] WHERE [Логин] = @login",
                ("@login", login));
            Assert.NotNull(lastLogin);
        }
        
        [Fact]
        public void AuthenticateUser_SQLInjectionInLogin_ReturnsNull()
        {
            // Arrange
            var maliciousLogin = "admin' OR '1'='1";
            var password = "testpass123";
            
            // Act
            var user = DbHelper.AuthenticateUser(maliciousLogin, password);
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_EmptyLogin_ReturnsNull()
        {
            // Arrange
            var login = "";
            var password = "testpass123";
            
            // Act
            var user = DbHelper.AuthenticateUser(login, password);
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_EmptyPassword_ReturnsNull()
        {
            // Arrange
            var login = "testuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user = DbHelper.AuthenticateUser(login, "");
            
            // Assert
            Assert.Null(user);
        }
        
        [Fact]
        public void AuthenticateUser_LoginWithSpaces_TrimsAndAuthenticates()
        {
            // Arrange
            var login = "testuser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user = DbHelper.AuthenticateUser("  testuser  ", password);
            
            // Assert
            Assert.NotNull(user);
            Assert.Equal(login, user.Логин);
        }
        
        [Fact]
        public void AuthenticateUser_CaseInsensitiveLogin_Authenticates()
        {
            // Arrange
            var login = "TestUser";
            var password = "testpass123";
            TestHelpers.CreateTestUser(login, password, 3);
            
            // Act
            var user1 = DbHelper.AuthenticateUser("testuser", password);
            var user2 = DbHelper.AuthenticateUser("TESTUSER", password);
            var user3 = DbHelper.AuthenticateUser("TeStUsEr", password);
            
            // Assert
            Assert.NotNull(user1);
            Assert.NotNull(user2);
            Assert.NotNull(user3);
            Assert.Equal(login, user1.Логин);
        }
    }
}

