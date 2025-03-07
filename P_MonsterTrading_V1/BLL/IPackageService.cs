using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IPackageService
    {
        public void CreatePackage(string token, List<Card> cards);
        public void BuyPackage(string token);
    }
}
