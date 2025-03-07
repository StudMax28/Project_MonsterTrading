using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class UserCardsService : IUserCardsService
    {
        private readonly IUserCardsRepository _ucardsRepository;
        private readonly IUserService _userService;
        private readonly ICardService _cardService;
        public UserCardsService()
        {
            _userService = new UserService();
            _cardService = new CardService();
            _ucardsRepository = new UserCardsRepository(Config.ConnectionString);
        }

        public void AddCardsToUser(Guid userId, List<Guid> packageCards)
        {
            _ucardsRepository.AddCardsToUser(userId, packageCards);
        }
        public List<Card> GetUserCards(string token)
        {
            var user = _userService.Authenticate(token);
            if (user == null)
                throw new Exception("Invalid Authentication!");
            var cards = _ucardsRepository.GetUserCards(user.UserID);
            List<Card> result = new List<Card>();
            foreach (var card in cards) 
            {
                result.Add(_cardService.GetCardById(card));
            }

            return result;
        }
        public Guid GetCardById(Guid userid, Guid cardid)
        {
            var card = _ucardsRepository.GetCardById(userid, cardid);
            if (card != null)
                return (Guid)card;
            else
                throw new Exception("No Card like this in Stack!");
        }
        public void TransferCards(Guid fromUserId, Guid cardId, Guid toUserId)
        {
            _ucardsRepository.TransferCard(fromUserId, cardId, toUserId);
        }
    }
}
