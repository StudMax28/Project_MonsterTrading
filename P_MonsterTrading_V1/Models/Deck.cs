using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Server.Models
{
    internal class Deck
    {
        public List<Card> Cards {  get; set; }

        public int MaxAmountCards = 4;

        public Deck(List<Card> cards)
        {
            this.Cards = cards;
        }
        public Deck() 
        {
            this.Cards = null;
        }
        public void AddCard(Card card)
        {
            
            Cards.Add(card);
        }

        public void RemoveCard(Card card)
        {
            Cards.Remove(card);
        }
        public override string ToString()
        {
            string body = "'Deck': { 'Cards': [";

            foreach (Card card in Cards)
            {
                body += "{";
                body += $"'CardID': {card.Id},\r\n";
                body += $"\"Name\": \"{card.Name}\",\r\n";
                body += $"\"Damage\": {card.Damage},\r\n";
                body += $"\"ElementType\": {(int)card.ElementType},\r\n"; 
                body += $"\"CardType\": {(int)card.CardType},\r\n";  
                body += $"\"Rarity\": {(int)card.Rarity},\r\n"; 
                body += $"\"CreatedAT\": \"{card.CreatedAT:yyyy-MM-ddTHH:mm:ss}\"";  
                body += "},\r\n";
            }
            if (body.EndsWith(",\r\n"))
            {
                body = body.Substring(0, body.Length - 3); 
            }

            body += "]}";

            return body;
        }


    }
}
