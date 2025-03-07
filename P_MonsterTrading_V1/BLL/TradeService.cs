using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class TradeService : ITradeService
    {
        private readonly ITradeRepository _tradeRepository;
        private readonly IUserService _userService;
        private readonly ICardService _cardService;
        private readonly IUserCardsService _usercardService;
        private readonly IDeckService _deckService;
        public TradeService()
        {
            _userService = new UserService();
            _cardService = new CardService();
            _deckService = new DeckService();
            _usercardService = new UserCardsService();
            _tradeRepository = new TradeRepository(Config.ConnectionString);
        }
        public TradeService(ITradeRepository mockTradeRepository,IUserService mockUserService,IUserCardsService mockUserCardService,IDeckService mockDeckService,ICardService mockCardService)
        {
            _userService = mockUserService;
            _cardService = mockCardService;
            _deckService = mockDeckService;
            _usercardService = mockUserCardService;
            _tradeRepository = mockTradeRepository;
        }
        public void CreateTrade(string token, TradeRequestToObjekt tradeRequest)
        {
            var user = _userService.Authenticate(token);
            var cardto = _usercardService.GetCardById(user.UserID, tradeRequest.CardToTrade);

            var deck = _deckService.GetUserDeck(token);
            foreach (var card in deck)            
            {
                if (card.Id == tradeRequest.CardToTrade)
                {
                    throw new Exception("The offered card is in the user's deck and cannot be traded.");
                }
            }
            CardType cardtype;
            if (tradeRequest.Type.ToLower().Contains("spell".ToLower()))
                cardtype = CardType.Spell;
            else
                cardtype = CardType.Monster;

            Trade trade = new Trade(tradeRequest.Id, user.UserID, cardto, cardtype, tradeRequest.MinimumDamage, TradeStatus.Pending, DateTime.Now);

            _tradeRepository.CreateTrade(trade);            
        }
        public void AcceptTrade(string token, Guid tradeId, Guid offeredCardId)
        {
            var user = _userService.Authenticate(token);
            var trade = _tradeRepository.GetTradeById(tradeId);
            if (trade == null)
            {
                throw new InvalidOperationException("Trade does not exist.");
            }
            if (trade.RequesterID == user.UserID)
                throw new InvalidOperationException("Cannot trade with oneself");

            if (trade.Status != TradeStatus.Pending)
            {
                throw new InvalidOperationException("Trade is no longer available.");
            }

            var offeredCard = _usercardService.GetCardById(user.UserID, offeredCardId);
            var ofcard = _cardService.GetCardById(offeredCard);
            if (!IsValidTrade(trade, ofcard))
            {
                throw new InvalidOperationException("The offered card does not meet trade conditions.");
            }
            _usercardService.TransferCards(trade.RequesterID, trade.CardToTrade, user.UserID);

            _usercardService.TransferCards(user.UserID, offeredCardId, trade.RequesterID);

            _tradeRepository.UpdateTradeStatus(tradeId, TradeStatus.Accepted, user.UserID);
        }
        internal bool IsValidTrade(Trade trade, Card offeredCard)
        {
            if (offeredCard == null) return false;

            if (trade.Type == CardType.Monster && offeredCard.CardType != CardType.Monster)
                return false;
            if (trade.Type == CardType.Spell && offeredCard.CardType != CardType.Spell)
                return false;

            if (trade.RequiredElement.HasValue && offeredCard.ElementType != trade.RequiredElement.Value)
                return false;

            if (offeredCard.Damage < trade.MinimumDamage)
                return false;

            return true;
        }
        public List<Trade> GetAllTrades(string token)
        {
            var user = _userService.Authenticate(token);
            return _tradeRepository.GetAllTrades();
        }
        public void DeleteTrade(string token, Guid tradeId)
        {
            var user = _userService.Authenticate(token);
            _tradeRepository.DeleteTrade(tradeId);
        }
    }
}
