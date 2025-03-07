using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface IUserCardsRepository
    {
        void AddCardsToUser(Guid userId, List<Guid> cards);
        List<Guid> GetUserCards(Guid userId);
        public Guid? GetCardById(Guid userid, Guid cardId);
        public void TransferCard(Guid fromUserId, Guid cardId, Guid toUserId);

    }
}
