using Npgsql;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface ICardsRepository
    {
        void AddCard(Card card);
        List<Card> GetRandomCards(int count);

        public Card GetCardById(Guid cardId);
    }
}
