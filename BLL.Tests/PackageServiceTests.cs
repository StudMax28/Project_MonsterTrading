using Moq;
using NSubstitute;
using Server.BLL;
using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Tests
{
    public class PackageServiceTests
    {

        private readonly IPackageRepository _packageRepository;
        private readonly IUserService _userService;
        private readonly IUserCardsService _userCardsService;
        private readonly ICardService _cardService;
        private readonly PackageService _packageService;

        public PackageServiceTests()
        {
            _packageRepository = Substitute.For<IPackageRepository>();
            _userService = Substitute.For<IUserService>();
            _userCardsService = Substitute.For<IUserCardsService>();
            _cardService = Substitute.For<ICardService>();

            _packageService = new PackageService(
                _packageRepository,
                _userService,
                _userCardsService,
                _cardService
            );
        }

        [Fact]
        public void CreatePackage_AdminUser_ShouldCreatePackage()
        {
            string token = "admin-token";
            var adminUser = new User { UserID = Guid.NewGuid(), Username = "admin" };
            var cards = new List<Card>
            {
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0)
            };

            _userService.Authenticate(token).Returns(adminUser);

            _packageService.CreatePackage(token, cards);

            _cardService.Received(5).AddCard(Arg.Any<Card>());
            _packageRepository.Received(1).CreatePackage(Arg.Any<Package>());
        }

        [Fact]
        public void CreatePackage_NonAdminUser_ShouldThrowException()
        {
            string token = "user-token";
            var normalUser = new User { UserID = Guid.NewGuid(), Username = "user" };
            var cards = new List<Card>
            {
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0),
                new Card(Guid.NewGuid(), "Fire Elf", 1, 0, 10, 0)
            };

            _userService.Authenticate(token).Returns(normalUser);

            Assert.Throws<ArgumentException>(() => _packageService.CreatePackage(token, cards));
        }

        [Fact]
        public void BuyPackage_UserHasEnoughCoins_ShouldDeductCoinsAndAssignCards()
        {
            string token = "user-token";
            var user = new User { UserID = Guid.NewGuid(), Username = "testuser", Coins = 10 };
            var packageId = Guid.NewGuid();
            var cardIds = new List<Guid> { packageId, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };

            _userService.Authenticate(token).Returns(user);
            _packageRepository.GetPackage().Returns(cardIds);

            _packageService.BuyPackage(token);

            _userService.Received(1).UpdateUserCoins(user.UserID, 5);
            _userCardsService.Received(1).AddCardsToUser(user.UserID, Arg.Any<List<Guid>>());
            _packageRepository.Received(1).DeletePackage(packageId);
        }

        [Fact]
        public void BuyPackage_UserHasNotEnoughCoins_ShouldThrowException()
        {
            string token = "user-token";
            var user = new User { UserID = Guid.NewGuid(), Username = "testuser", Coins = 2 };

            _userService.Authenticate(token).Returns(user);

            Assert.Throws<Exception>(() => _packageService.BuyPackage(token));
        }

        [Fact]
        public void BuyPackage_NoPackageLeft_ShouldThrowException()
        {
            string token = "user-token";
            var user = new User { UserID = Guid.NewGuid(), Username = "testuser", Coins = 10 };

            _userService.Authenticate(token).Returns(user);
            _packageRepository.GetPackage().Returns((List<Guid>)null);

            Assert.Throws<InvalidOperationException>(() => _packageService.BuyPackage(token));
        }
    }
}
