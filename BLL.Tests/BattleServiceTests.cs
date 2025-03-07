using NSubstitute;
using Server.BLL;
using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Tests
{
    public class BattleServiceTests
    {

        private readonly IUserService _userService;
        private readonly IDeckService _deckService;
        private readonly BattleService _battleService;

        public BattleServiceTests()
        {
            _userService = Substitute.For<IUserService>();
            _deckService = Substitute.For<IDeckService>();
            _battleService = new BattleService(_userService, _deckService);
        }


        [Fact]
        public void ResolveBattle_GoblinVsDragon_Player2Wins()
        {
            var battleLog = new List<string>();
            var card1 = new Card("Goblin", CardType.Monster, ElementType.Normal, 10);
            var card2 = new Card("Dragon", CardType.Monster, ElementType.Fire, 20);
            var currentWeather = ElementalWeather.Clear;  

            var result = _battleService.ResolveBattle(card1, card2, currentWeather, battleLog);

            Assert.Equal(2, result[0]);  // Spieler 2 gewinnt
            Assert.Equal(10, result[1]);  // Schaden von Karte 1
            Assert.Equal(20, result[2]);  // Schaden von Karte 2
            Assert.Contains("Goblin is too afraid to fight Dragon", battleLog[0]);
        }

        [Fact]
        public void ResolveBattle_WizzardVsOrk_Player1Wins()
        {
            var battleLog = new List<string>();
            var card1 = new Card("Wizzard", CardType.Monster, ElementType.Normal, 15);
            var card2 = new Card("Ork", CardType.Monster, ElementType.Normal, 18);
            var currentWeather = ElementalWeather.Clear;

            var result = _battleService.ResolveBattle(card1, card2, currentWeather, battleLog);

            Assert.Equal(1, result[0]);  // Spieler 1 gewinnt
            Assert.Equal(15, result[1]);  // Schaden von Karte 1
            Assert.Equal(18, result[2]);  // Schaden von Karte 2
            Assert.Contains("Wizzard controls the Ork", battleLog[0]);
        }

        [Fact]
        public void ResolveBattle_WeatherEffect_Rainstorm()
        {
            var battleLog = new List<string>();
            var card1 = new Card("WaterElf", CardType.Monster, ElementType.Water, 15);
            var card2 = new Card("FireElf", CardType.Monster, ElementType.Fire, 15);
            var currentWeather = ElementalWeather.Rainstorm;  

            var result = _battleService.ResolveBattle(card1, card2, currentWeather, battleLog);

            Assert.Equal(1, result[0]);  // Spieler 1 gewinnt
            Assert.Equal(18, result[1]);  // Schaden von Karte 1 (15 * 1.2)
            Assert.Equal(12, result[2]);  // Schaden von Karte 2 (15 * 0.8)
        }

        [Fact]
        public void ResolveBattle_FireVsWater_SpellEffect()
        {
            var battleLog = new List<string>();
            var card1 = new Card("FireSpell", CardType.Spell, ElementType.Fire, 30);
            var card2 = new Card("WaterSpell", CardType.Spell, ElementType.Water, 25);
            var currentWeather = ElementalWeather.Clear;

            var result = _battleService.ResolveBattle(card1, card2, currentWeather, battleLog);

            Assert.Equal(2, result[0]);  // Spieler 1 gewinnt
            Assert.Equal(15, result[1]);  // Schaden von Karte 1 (30 * 0.5)
            Assert.Equal(50, result[2]);  // Schaden von Karte 2 (25 * 2)
        }

        [Fact]
        public void ResolveBattle_NormalFight_Player1Wins()
        {
            var battleLog = new List<string>();
            var card1 = new Card("Knight", CardType.Monster, ElementType.Normal, 50);
            var card2 = new Card("Dragon", CardType.Monster, ElementType.Fire, 40);
            var currentWeather = ElementalWeather.Clear;  

            var result = _battleService.ResolveBattle(card1, card2, currentWeather, battleLog);

            Assert.Equal(1, result[0]);  // Spieler 1 gewinnt
            Assert.Equal(50, result[1]);  // Schaden von Karte 1
            Assert.Equal(40, result[2]);  // Schaden von Karte 2
        }
        [Fact]
        public void ApplyMonsterSynergyBonus_BonusApplied_WhenMoreThanOneMatchingMonsterCard()
        {
            var cards = new List<Card>
        {
            new Card("Goblin Warrior", CardType.Monster, ElementType.Normal, 10),
            new Card("Goblin Archer", CardType.Monster, ElementType.Normal, 12),
            new Card("Troll", CardType.Monster, ElementType.Normal, 20),
            new Card("Dragon", CardType.Monster, ElementType.Fire, 30)
        };

            var deck = new Deck(cards);

            //var battleService = new BattleService(); 
            _battleService.ApplyMonsterSynergyBonus(deck);

            Assert.Equal((int)(10 * 1.1), deck.Cards[0].Damage);  
            Assert.Equal((int)(12 * 1.1), deck.Cards[1].Damage);  
            Assert.Equal(20, deck.Cards[2].Damage);         
            Assert.Equal(30, deck.Cards[3].Damage);         
        }

        [Fact]
        public void ApplyMonsterSynergyBonus_NoBonusApplied_WhenLessThanTwoMatchingMonsterCards()
        {
            // Arrange
            var cards = new List<Card>
            {
                new Card("Goblin Warrior", CardType.Monster, ElementType.Normal, 10),
                new Card("Troll", CardType.Monster, ElementType.Normal, 20),
                new Card("Dragon", CardType.Monster, ElementType.Fire, 30),
                new Card("WaterSpell", CardType.Spell, ElementType.Fire, 30)
            };

            var deck = new Deck(cards);

            var battleService = new BattleService();
            battleService.ApplyMonsterSynergyBonus(deck);

            Assert.Equal(10, deck.Cards[0].Damage); 
            Assert.Equal(20, deck.Cards[1].Damage); 
            Assert.Equal(30, deck.Cards[2].Damage); 
        }
    }
}
