using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface ITradeRepository
    {
        public void CreateTrade(Trade trade);
        public Trade GetTradeById(Guid tradeId);
        public void UpdateTradeStatus(Guid tradeId, TradeStatus status, Guid receiverId);
        public List<Trade> GetAllTrades();
        public void DeleteTrade(Guid tradeid);
    }
}
