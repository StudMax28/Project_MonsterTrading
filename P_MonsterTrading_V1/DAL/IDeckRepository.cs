using Npgsql;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface IDeckRepository
    {
        public void SetUserDeck(Guid userId, List<Guid> deck);
        public List<Guid>? GetUserDeck(Guid userId);
    }
}
