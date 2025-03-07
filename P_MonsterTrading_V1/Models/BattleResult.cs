using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    internal class BattleResult
    {
        public string Winner { get; set; }
        public string Loser { get; set; }
        public List<string> Log { get; set; }

        public BattleResult(string winner, string loser, List<string> log)
        {
            this.Winner = winner;
            this.Loser = loser;
            this.Log = log;            
        }
        public BattleResult()
        {
            
        }
    }
}
