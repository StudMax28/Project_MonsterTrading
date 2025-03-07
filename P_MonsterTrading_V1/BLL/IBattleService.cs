using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IBattleService
    {
        public BattleResult StartBattle(User player1Id, User player2Id);
    }
}
