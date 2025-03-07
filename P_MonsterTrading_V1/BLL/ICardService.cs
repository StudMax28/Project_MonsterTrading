using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface ICardService
    {
        public void AddCard(Card card);
        public Card GetCardById(Guid id);
    }
}
