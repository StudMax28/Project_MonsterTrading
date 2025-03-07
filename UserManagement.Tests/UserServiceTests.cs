using System;
using System.Collections.Generic;
using NSubstitute;
using Server.BLL;
using Server.DAL;
using Server.Models;
using Xunit;

namespace UserManagement.Tests
{
    public class UserServiceTests
    {
        private readonly IUserRepository _mockRepo;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockRepo = Substitute.For<IUserRepository>();  // Mock-Repository
            _userService = new UserService(_mockRepo);      // Service mit Mock-Repo
        }

        // ✅ TEST: Erfolgreiches Login mit gültigem Token
        [Fact]
        public void Login_ValidUser_ReturnsToken()
        {
            // Arrange
            var user = new User { Username = "testuser", Password = "securepassword", Token = "valid_token", TokenExpireAt = DateTime.UtcNow.AddMinutes(10) };
            _mockRepo.GetUserBasic("testuser").Returns(user);

            // Act
            var token = _userService.Login("testuser", "securepassword");

            // Assert
            Assert.Equal("valid_token", token);
        }

        // ✅ TEST: Login mit falschem Passwort schlägt fehl
        [Fact]
        public void Login_InvalidPassword_ReturnsNull()
        {
            // Arrange
            var user = new User { Username = "testuser", Password = "correctpassword" };
            _mockRepo.GetUserBasic("testuser").Returns(user);

            // Act
            var token = _userService.Login("testuser", "wrongpassword");

            // Assert
            Assert.Null(token);
        }

        // ✅ TEST: Login mit abgelaufenem Token generiert neuen Token
        [Fact]
        public void Login_ExpiredToken_GeneratesNewToken()
        {
            // Arrange
            var user = new User { Username = "testuser", Password = "securepassword", Token = "old_token", TokenExpireAt = DateTime.UtcNow.AddMinutes(-10) };
            _mockRepo.GetUserBasic("testuser").Returns(user);
            _mockRepo.When(repo => repo.UpdateToken("testuser", Arg.Any<string>(), Arg.Any<DateTime>())).Do(x => { });

            // Act
            var newToken = _userService.Login("testuser", "securepassword");

            // Assert
            Assert.NotNull(newToken);
            Assert.NotEqual("old_token", newToken);
            _mockRepo.Received(1).UpdateToken("testuser", Arg.Any<string>(), Arg.Any<DateTime>());
        }

        // ✅ TEST: Registrierung eines neuen Nutzers
        [Fact]
        public void Register_NewUser_ReturnsToken()
        {
            // Arrange
            _mockRepo.GetUserBasic("newuser").Returns((User)null);

            // Act
            var token = _userService.Register("newuser", "securepassword");

            // Assert
            Assert.NotNull(token);
            _mockRepo.Received(1).CreateUser(Arg.Is<User>(u => u.Username == "newuser" && u.Token == token));
        }

        // ✅ TEST: Registrierung schlägt fehl, wenn der Nutzer bereits existiert
        [Fact]
        public void Register_ExistingUser_ReturnsNull()
        {
            // Arrange
            var existingUser = new User { Username = "existinguser", Password = "password" };
            _mockRepo.GetUserBasic("existinguser").Returns(existingUser);

            // Act
            var token = _userService.Register("existinguser", "newpassword");

            // Assert
            Assert.Null(token);
            _mockRepo.DidNotReceive().CreateUser(Arg.Any<User>());
        }

        // ✅ TEST: Registrierung mit leerem Benutzernamen oder Passwort schlägt fehl
        [Theory]
        [InlineData("", "password")]
        [InlineData("username", "")]
        [InlineData("", "")]
        public void Register_InvalidInput_ReturnsNull(string username, string password)
        {
            // Act
            var token = _userService.Register(username, password);

            // Assert
            Assert.Null(token);
        }

        // ✅ TEST: Authentifizierung mit gültigem Token
        [Fact]
        public void Authenticate_ValidToken_ReturnsTrue()
        {
            // Arrange
            var user = new User { Username = "testuser", Token = "valid_token", TokenExpireAt = DateTime.UtcNow.AddMinutes(10) };
            _mockRepo.GetUserBasic("testuser").Returns(user);

            // Act
            var result = _userService.Authenticate("valid_token", "testuser");

            // Assert
            Assert.True(result);
        }

        // ✅ TEST: Authentifizierung mit abgelaufenem Token schlägt fehl
        [Fact]
        public void Authenticate_ExpiredToken_ReturnsFalse()
        {
            // Arrange
            var user = new User { Username = "testuser", Token = "valid_token", TokenExpireAt = DateTime.UtcNow.AddMinutes(-10) };
            _mockRepo.GetUserBasic("testuser").Returns(user);

            // Act
            var result = _userService.Authenticate("valid_token", "testuser");

            // Assert
            Assert.False(result);
        }

        // ✅ TEST: Authentifizierung mit falschem Token schlägt fehl
        [Fact]
        public void Authenticate_WrongToken_ReturnsFalse()
        {
            // Arrange
            var user = new User { Username = "testuser", Token = "correct_token", TokenExpireAt = DateTime.UtcNow.AddMinutes(10) };
            _mockRepo.GetUserBasic("testuser").Returns(user);

            // Act
            var result = _userService.Authenticate("wrong_token", "testuser");

            // Assert
            Assert.False(result);
        }
        /*
        // ✅ TEST: BuyPackage() sollte (derzeit) nichts tun
        [Fact]
        public void BuyPackage_DoesNotThrowException()
        {
            // Act & Assert
            var exception = Record.Exception(() => _userService.BuyPackage(new List<Card>()));
            Assert.Null(exception);
        }

        // ✅ TEST: SetDeck() sollte (derzeit) nichts tun
        [Fact]
        public void SetDeck_DoesNotThrowException()
        {
            // Act & Assert
            var exception = Record.Exception(() => _userService.SetDeck(new Deck()));
            Assert.Null(exception);
        }
        */
    }
}
