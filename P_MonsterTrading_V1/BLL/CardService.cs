using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class CardService : ICardService
    {
        private readonly ICardsRepository _cardRepository;

        public CardService()
        {
            _cardRepository = new CardsRepository(Config.ConnectionString);
        }
        public CardService(ICardsRepository _mockrepo)
        {
            _cardRepository = _mockrepo;
        }

        public void AddCard(Card card)
        {
            //nachschauen ob karte existiert
            if(_cardRepository.GetCardById(card.Id) == null)
            {
                if (card.Name.Contains("Spell"))
                    card.CardType = CardType.Spell;
                else
                    card.CardType = CardType.Monster;

                if (card.Name.Contains("Water"))
                    card.ElementType = ElementType.Water;
                else if (card.Name.Contains("Fire"))
                    card.ElementType = ElementType.Fire;
                else
                    card.ElementType = ElementType.Normal;

                card.CreatedAT = DateTime.Now;
                _cardRepository.AddCard(card);
            }
        }
        public Card GetCardById(Guid id)
        {
            Card card = _cardRepository.GetCardById(id);
            if (card == null)
                throw new Exception("Card not found");
            return card;
        }
    }
}
