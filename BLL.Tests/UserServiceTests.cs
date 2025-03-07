using System;
using NSubstitute;
using Server.BLL;
using Server.DAL;
using Server.Models;
using Xunit;
namespace Server.Tests
{
    public class UserServiceTests
    {
        private readonly IUserRepository _userRepository;
        private readonly ICardService _cardService;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepository = Substitute.For<IUserRepository>();
            _cardService = Substitute.For<ICardService>();
            _userService = new UserService(_userRepository, _cardService);
        }

        [Fact]
        public void Register_ValidUser_ShouldCreateUser()
        {
            string username = "testuser";
            string password = "securepassword";
            _userRepository.GetUserBasic(username).Returns((User)null); 

            var result = _userService.Register(username, password);

            Assert.Equal("created", result);
            _userRepository.Received(1).CreateUser(Arg.Any<User>());
        }

        [Fact]
        public void Register_UserAlreadyExists_ShouldReturnNull()
        {
            string username = "existinguser";
            string password = "password";
            var existingUser = new User { Username = username };
            _userRepository.GetUserBasic(username).Returns(existingUser);

            var result = _userService.Register(username, password);

            Assert.Null(result);
            _userRepository.DidNotReceive().CreateUser(Arg.Any<User>());
        }

        [Fact]
        public void Login_CorrectCredentials_ShouldReturnToken()
        {
            string username = "testuser";
            string password = "securepassword";
            var user = new User { Username = username, Password = password, Token = "valid-token", TokenExpireAt = DateTime.UtcNow.AddMinutes(10) };
            _userRepository.GetUserBasic(username).Returns(user);
            var result = _userService.Login(username, password);

            Assert.Equal("valid-token", result);
        }

        [Fact]
        public void Login_WrongPassword_ShouldThrowException()
        {
            string username = "testuser";
            string password = "wrongpassword";
            var user = new User { Username = username, Password = "correctpassword" };
            _userRepository.GetUserBasic(username).Returns(user);

            Assert.Throws<Exception>(() => _userService.Login(username, password));
        }

        [Fact]
        public void Login_ExpiredToken_ShouldGenerateNewToken()
        {
            string username = "testuser";
            string password = "securepassword";
            var expiredUser = new User
            {
                Username = username,
                Password = password,
                Token = "expired-token",
                TokenExpireAt = DateTime.UtcNow.AddMinutes(-1) // Token abgelaufen
            };
            _userRepository.GetUserBasic(username).Returns(expiredUser);

            var result = _userService.Login(username, password);

            Assert.NotNull(result);
            _userRepository.Received(1).UpdateToken(username, Arg.Any<string>(), Arg.Any<DateTime>());
        }

        [Fact]
        public void Authenticate_ValidToken_ShouldReturnUser()
        {
            string token = "valid-token";
            var user = new User { Username = "testuser", Token = token, TokenExpireAt = DateTime.UtcNow.AddMinutes(10) };
            _userRepository.Authenticate(token).Returns(user);

            var result = _userService.Authenticate(token);

            Assert.NotNull(result);
            Assert.Equal("testuser", result.Username);
        }

        [Fact]
        public void Authenticate_InvalidToken_ShouldThrowException()
        {
            string token = "invalid-token";
            _userRepository.Authenticate(token).Returns((User)null);

            Assert.Throws<Exception>(() => _userService.Authenticate(token));
        }

        [Fact]
        public void Authenticate_ExpiredToken_ShouldThrowException()
        {
            string token = "expired-token";
            var expiredUser = new User { Username = "testuser", Token = token, TokenExpireAt = DateTime.UtcNow.AddMinutes(-1) };
            _userRepository.Authenticate(token).Returns(expiredUser);

            Assert.Throws<Exception>(() => _userService.Authenticate(token));
        }
    }
}
