using NSubstitute;
using Server.BLL;
using Server.Models;
using Server.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Tests
{
    public class CardServiceTests
    {
        private readonly ICardsRepository cardRepository;
        private readonly CardService cardService;

        public CardServiceTests()
        {
            cardRepository = Substitute.For<ICardsRepository>();
            cardService = new CardService(cardRepository);
        }


        [Fact]
        public void AddCard_ShouldNotAddCard_WhenCardAlreadyExists()
        {
            var card = new Card(Guid.NewGuid(), "Fire Wizard", 0, 0, 30, 0);

            cardRepository.GetCardById(card.Id).Returns(card);

            cardService.AddCard(card);

            cardRepository.DidNotReceive().AddCard(Arg.Any<Card>());
        }
    }

}
