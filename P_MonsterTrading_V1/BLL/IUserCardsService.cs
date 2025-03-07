using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IUserCardsService
    {
        public void AddCardsToUser(Guid userId, List<Guid> packageCards);
        public List<Card> GetUserCards(string token);
        public Guid GetCardById(Guid userid, Guid cardid);
        public void TransferCards(Guid fromUserId, Guid cardId, Guid toUserId);
    }
}
