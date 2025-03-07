using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IDeckService
    {

        public void SetUserDeck(string token, List<Guid> cardsids);
        public List<Card> GetUserDeck(string token);
    }
}
