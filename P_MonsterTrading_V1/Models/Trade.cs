using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    internal class Trade
    {
        public Guid Id { get; set; }
        public Guid RequesterID { get; set; }
        public Guid? ReceiverID { get; set; }
        public Guid CardToTrade { get; set; }
        public CardType Type { get; set; } 
        public ElementType? RequiredElement { get; set; }  
        public int MinimumDamage { get; set; }
        public TradeStatus Status { get; set; }  
        public DateTime CreatedAt { get; set; }

        public Trade(Guid id, Guid requesterID, Guid cardToTrade, CardType type, int minimumDamage, TradeStatus status, DateTime createdAt, Guid? receiverID = null, ElementType? requiredElement = null)
        {
            Id = id;  
            RequesterID = requesterID;
            ReceiverID = receiverID;
            CardToTrade = cardToTrade;
            Type = type;
            RequiredElement = requiredElement;
            MinimumDamage = minimumDamage;
            Status = status;
            CreatedAt = createdAt;
        }
    }
}
