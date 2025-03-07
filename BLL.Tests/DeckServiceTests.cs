using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NSubstitute;
using Server.BLL;
using Server.DAL;
using Server.Models;

namespace Server.Tests
{

    public class DeckServiceTests
    {
        private IUserService mockUserService;
        private IDeckRepository mockDeckRepository;
        private IUserCardsService mockUserCardService;
        private ICardService mockCardService;
        private DeckService deckService;

        public DeckServiceTests()
        {
            mockUserService = Substitute.For<IUserService>();
            mockDeckRepository = Substitute.For<IDeckRepository>();
            mockUserCardService = Substitute.For<IUserCardsService>();
            mockCardService = Substitute.For<ICardService>();

            deckService = new DeckService(mockDeckRepository, mockUserService, mockUserCardService, mockCardService);
        }

        [Fact]
        public void SetUserDeck_ShouldThrowException_WhenCardCountIsNotFour()
        {
            var token = "valid-token";
            var user = new User { UserID = Guid.NewGuid() };
            mockUserService.Authenticate(token).Returns(user);

            var invalidCardIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }; 

            var exception = Assert.Throws<Exception>(() => deckService.SetUserDeck(token, invalidCardIds));
            Assert.Equal("There have to be 4 cards in the deck!", exception.Message);
        }

        [Fact]
        public void SetUserDeck_ShouldSetDeck_WhenConditionsAreMet()
        {
            var token = "valid-token";
            var user = new User { UserID = Guid.NewGuid() };

            var oldCardIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
            var newCardIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };

            mockUserService.Authenticate(token).Returns(user);
            mockDeckRepository.GetUserDeck(user.UserID).Returns(oldCardIds);

            deckService.SetUserDeck(token, newCardIds);

            mockDeckRepository.Received(1).SetUserDeck(user.UserID, newCardIds);
        }

        [Fact]
        public void GetUserDeck_ShouldReturnDeck_WhenUserHasCards()
        {
            var token = "valid-token";
            var user = new User { UserID = Guid.NewGuid() };

            var cardIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };
            var cards = cardIds.Select(id => new Card(id, "Fire Elf", 1, 0, 10, 0)).ToList();

            mockUserService.Authenticate(token).Returns(user);
            mockDeckRepository.GetUserDeck(user.UserID).Returns(cardIds);
            foreach (var card in cards)
            {
                mockCardService.GetCardById(card.Id).Returns(card);
            }

            var result = deckService.GetUserDeck(token);

            Assert.Equal(4, result.Count);
            Assert.All(result, card => Assert.Contains(card.Id, cardIds));
        }
    }
}
