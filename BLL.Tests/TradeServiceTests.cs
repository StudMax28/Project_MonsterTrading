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
    public class TradeServiceTests
    {
        private readonly IUserService mockUserService;
        private readonly ICardService mockCardService;
        private readonly IUserCardsService mockUserCardService;
        private readonly IDeckService mockDeckService;
        private readonly ITradeRepository mockTradeRepository;
        private readonly TradeService tradeService;

        public TradeServiceTests()
        {
            mockUserService = Substitute.For<IUserService>();
            mockCardService = Substitute.For<ICardService>();
            mockUserCardService = Substitute.For<IUserCardsService>();
            mockDeckService = Substitute.For<IDeckService>();
            mockTradeRepository = Substitute.For<ITradeRepository>();

            tradeService = new TradeService(mockTradeRepository, mockUserService, mockUserCardService, mockDeckService, mockCardService);
        }

        [Fact]
        public void IsValidTrade_ShouldReturnFalse_WhenCardDoesNotMeetConditions()
        {
            var trade = new Trade
            (
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                CardType.Spell,
                15, 
                TradeStatus.Pending,
                DateTime.UtcNow,
                null,
                null
            );
            var offeredCard = new Card(Guid.NewGuid(), "Fire Elf", 1, 2, 10, 0); 

            var tradeService = new TradeService();

            var result = tradeService.IsValidTrade(trade, offeredCard);

            Assert.False(result);
        }
    }

}
