using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{   

    public class Card
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
        public int BaseDamage { get; private set; }
        public ElementType ElementType { get; set; }
        public CardType CardType { get; set; }

        public Rarity Rarity { get; set; }

        public DateTime CreatedAT { get; set; }

        
        public Card(Guid cardid, string name,  int elt, int ct, int damage, int rarity)
        {
            this.Id = cardid;
            this.Name = name;
            this.Damage = damage;
            this.BaseDamage = damage;
            this.ElementType = (ElementType)elt;
            this.CardType = (CardType)ct;
            this.Rarity = (Rarity)rarity;            
        }
        public Card(Guid cardid, string name, int elt, int ct, int damage, int rarity, DateTime time)
        {
            this.Id = cardid;
            this.Name = name;
            this.Damage = damage;
            this.BaseDamage = damage;
            this.ElementType = (ElementType)elt;
            this.CardType = (CardType)ct;
            this.Rarity = (Rarity)rarity;
            this.CreatedAT = time;
        }
        [JsonConstructor]
        public Card(Guid cardid, string name, int elt, int ct, float damage, int rarity)
        {
            this.Id = cardid;
            this.Name = name;
            this.Damage = (int)damage;
            this.BaseDamage = (int)damage;
            this.ElementType = (ElementType)elt;
            this.CardType = (CardType)ct;
            this.Rarity = (Rarity)rarity;
        }
        public Card(string name, CardType ct, ElementType elt, int damage)
        {
            this.Id = Guid.NewGuid();
            this.Name = name;
            this.Damage = damage;
            this.BaseDamage = damage;
            this.ElementType = elt;
            this.CardType = ct;
            this.Rarity = 0;
        }
        public void ResetDamage()
        {
            this.Damage = this.BaseDamage;
        }
    }
}
