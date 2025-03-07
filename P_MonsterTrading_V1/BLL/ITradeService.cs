using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface ITradeService
    {
        public void CreateTrade(string token, TradeRequestToObjekt tradeRequest);
        public void AcceptTrade(string token, Guid tradeId, Guid offeredCardId);
        public List<Trade> GetAllTrades(string token);
        public void DeleteTrade(string token, Guid tradeId);
    }
}
