using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    internal class Package
    {
        public Guid? PackageID { get; set; }
        public List<Card> PackageCards { get; set; }
        public int MaxAmountCards = 5;

        public Package(Guid? ID, List<Card> cards)
        {
            this.PackageID = ID;
            this.PackageCards = cards;
        }
        public Package()
        {
            this.PackageCards = null;
        }
        
    }
}
