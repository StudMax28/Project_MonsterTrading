using Newtonsoft.Json.Linq;
using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class DeckService : IDeckService
    {
        private readonly IDeckRepository _deckRepository;
        private readonly IUserService _userService;
        private readonly ICardService _cardService;
        private readonly IUserCardsService _usercardService;
        public DeckService()
        {
            _userService = new UserService();
            _cardService = new CardService();
            _usercardService = new UserCardsService();
            _deckRepository = new DeckRepository(Config.ConnectionString);
        }
        public DeckService(IDeckRepository _mockdrepo, IUserService _mockuserservice, IUserCardsService _mockusercardservice, ICardService _mockcardservice)
        {
            _userService = _mockuserservice;
            _cardService = _mockcardservice;
            _usercardService = _mockusercardservice;
            _deckRepository = _mockdrepo;
        }

        public void SetUserDeck(string token, List<Guid> cardsids)
        {
            var user = _userService.Authenticate(token);
            if (cardsids.Count() > 4 || cardsids.Count() < 4)
                throw new Exception("There have to be 4 cards in the deck!");
            List<Guid>? oldcardsids = _deckRepository.GetUserDeck(user.UserID);
            //HashSet hat eine geeignete Methode um GuidListen zu vergleichen unabhängig von position der elemente
            if(oldcardsids != null)
            {
                HashSet<Guid> oldcards = new HashSet<Guid>(oldcardsids);
                HashSet<Guid> newcards = new HashSet<Guid>(cardsids);
                if (new HashSet<Guid>(oldcards).SetEquals(newcards))
                {
                    throw new Exception("All cards are the same!");
                }
            }
            foreach (var card in cardsids)
            {
                _usercardService.GetCardById(user.UserID, card);
            }
            _deckRepository.SetUserDeck(user.UserID, cardsids);
        }

        public List<Card> GetUserDeck(string token)
        {
            var user = _userService.Authenticate(token);
            var cardsids = _deckRepository.GetUserDeck(user.UserID);
            List<Card> result = new List<Card>();
            if(cardsids != null)
            {
                foreach (var card in cardsids) 
                {
                    result.Add(_cardService.GetCardById(card));
                }
            }
            return result;

        }
    }
}
