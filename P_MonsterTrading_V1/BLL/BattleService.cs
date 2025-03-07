using Server.DAL;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal class BattleService : IBattleService
    {
        private readonly IUserService _userService;
        private readonly IDeckService _deckService;

        public BattleService()
        {
            _userService = new UserService();
            _deckService = new DeckService();
        }
        public BattleService(IUserService _mus, IDeckService _mds)
        {
            _userService = _mus;
            _deckService = _mds;
        }

        public BattleResult StartBattle(User player1Id, User player2Id)
        {
            Deck player1Deck = new Deck(_deckService.GetUserDeck(player1Id.Token));
            Deck player2Deck = new Deck(_deckService.GetUserDeck(player2Id.Token));

            if(player1Deck == null || player2Deck == null)
                throw new InvalidOperationException("Both players must have a valid deck.");

            //List<Card> player1Deck = new List<Card>(deck1.Cards);            
            //List<Card> player2Deck = new List<Card>(deck2.Cards);

            List<string> battleLog = new List<string>();

            int round = 0;

            //Global Weather Effect
            ElementalWeather currentWeather = GetRandomWeatherEffect();
            battleLog.Add($"Weather Effect: {currentWeather}");


            while(player1Deck.Cards.Count > 0 && player2Deck.Cards.Count > 0 && round < 100)
            {
                round++;
                ApplyMonsterSynergyBonus(player1Deck);
                ApplyMonsterSynergyBonus(player2Deck);

                var card1 = GetRandomCard(player1Deck);
                var card2 = GetRandomCard(player2Deck);

                List<int> winner = ResolveBattle(card1, card2, currentWeather, battleLog);

                if(winner[0] == 1)
                {
                    player1Deck.AddCard(card2);
                    player2Deck.RemoveCard(card2);
                }
                else if(winner[0] == 2)
                {
                    player2Deck.AddCard(card1);
                    player1Deck.RemoveCard(card1);
                }

                string winnerText;
                if(winner[0] == 0)
                    winnerText = "Draw";
                else
                    winnerText = $"Player {winner[0]}";

                string logEntry = $"\nRound {round}: {card1.Name} ({winner[1]} DMG) vs {card2.Name} ({winner[2]} DMG) -> Winner: {winnerText}";
                battleLog.Add(logEntry);
            }

            User matchWinner = new User();
            if(player1Deck.Cards.Count > player2Deck.Cards.Count)
            {
                matchWinner.UserID = player1Id.UserID;
                matchWinner.Username = player1Id.Username;
                matchWinner.Elo = player1Id.Elo;
                matchWinner.GamesPlayed = player1Id.GamesPlayed + 1;

            }
            else
            {
                matchWinner.UserID = player2Id.UserID;
                matchWinner.Username = player2Id.Username;
                matchWinner.Elo = player2Id.Elo;
                matchWinner.GamesPlayed = player2Id.GamesPlayed + 1;

            }

            User matchLoser = new User();
            if(player1Deck.Cards.Count < player2Deck.Cards.Count)
            {
                matchLoser.UserID = player1Id.UserID;
                matchLoser.Username = player1Id.Username;
                matchLoser.Elo = player1Id.Elo;
                matchLoser.GamesPlayed = player1Id.GamesPlayed + 1;

            }
            else
            {
                matchLoser.UserID = player2Id.UserID;
                matchLoser.Username = player2Id.Username;
                matchLoser.Elo = player2Id.Elo;
                matchLoser.GamesPlayed = player2Id.GamesPlayed + 1;

            }

            if(player1Deck.Cards.Count > 0 && player2Deck.Cards.Count > 0)
            {
                battleLog.Add("Match ended in a draw. No ELO changes.");
                _userService.UpdateElo(player1Id.UserID, player1Id.Elo, player1Id.GamesPlayed + 1);
                _userService.UpdateElo(player2Id.UserID, player2Id.Elo, player2Id.GamesPlayed + 1);
                return new BattleResult
                {
                    Winner = "Tie",
                    Loser = "Tie",
                    Log = battleLog
                };
            }
            else
            {
                _userService.UpdateElo(matchWinner.UserID, matchWinner.Elo+3, matchWinner.GamesPlayed);
                _userService.UpdateElo(matchLoser.UserID, matchLoser.Elo -5, matchLoser.GamesPlayed);
                battleLog.Add($"Match Winner: Player {matchWinner}");
            }

            return new BattleResult
            {
                Winner = matchWinner.Username,
                Loser = matchLoser.Username,
                Log = battleLog
            };
        }

        private Card GetRandomCard(Deck deck)
        {
            Random random = new Random();
            return deck.Cards[random.Next(deck.Cards.Count)];
        }

        internal List<int> ResolveBattle(Card card1, Card card2, ElementalWeather currentWeather, List<string> battleLog)
        {

            double damage1 = card1.Damage;
            double damage2 = card2.Damage;

            if(card1.Name.Contains("Goblin") && card2.Name.Contains("Dragon"))
            {
                battleLog.Add($"Special Rule: Goblin is too afraid to fight Dragon. {card2.Name} wins!");
                return new List<int> { 2, (int)damage1, (int)damage2 };
            }
            if(card2.Name.Contains("Goblin") && card1.Name.Contains("Dragon"))
            {
                battleLog.Add($"Special Rule: Goblin is too afraid to fight Dragon. {card1.Name} wins!");
                return new List<int> { 1, (int)damage1, (int)damage2 };
            }
            if(card1.Name.Contains("Wizzard") && card2.Name.Contains("Ork"))
            {
                battleLog.Add($"Special Rule: Wizzard controls the Ork. {card1.Name} wins!");
                return new List<int> { 1, (int)damage1, (int)damage2 };
            }
            if(card2.Name.Contains("Wizzard") && card1.Name.Contains("Ork"))
            {
                battleLog.Add($"Special Rule: Wizzard controls the Ork. {card2.Name} wins!");
                return new List<int> { 2, (int)damage1, (int)damage2 };
            }
            if(card1.Name.Contains("Knight") && card2.CardType == CardType.Spell && card2.ElementType == ElementType.Water)
            {
                battleLog.Add($"Special Rule: Knight drowns from WaterSpell. {card2.Name} wins!");
                return new List<int> { 2, (int)damage1, (int)damage2 };
            }
            if(card2.Name.Contains("Knight") && card1.CardType == CardType.Spell && card1.ElementType == ElementType.Water)
            {
                battleLog.Add($"Special Rule: Knight drowns from WaterSpell. {card1.Name} wins!");
                return new List<int> { 1, (int)damage1, (int)damage2 };
            }
            if(card1.Name.Contains("Kraken") && card2.CardType == CardType.Spell)
            {
                battleLog.Add($"Special Rule: Kraken is immune to spells. {card1.Name} wins!");
                return new List<int> { 1, (int)damage1, (int)damage2 };
            }
            if(card2.Name.Contains("Kraken") && card1.CardType == CardType.Spell)
            {
                battleLog.Add($"Special Rule: Kraken is immune to spells. {card2.Name} wins!");
                return new List<int> { 2, (int)damage1, (int)damage2 };
            }
            if(card1.Name.Contains("FireElf") && card2.Name.Contains("Dragon"))
            {
                battleLog.Add($"Special Rule: FireElves evade Dragons. {card1.Name} wins!");
                return new List<int> { 1, (int)damage1, (int)damage2 };
            }
            if(card2.Name.Contains("FireElf") && card1.Name.Contains("Dragon"))
            {
                battleLog.Add($"Special Rule: FireElves evade Dragons. {card2.Name} wins!");
                return new List<int> { 2, (int)damage1, (int)damage2 };
            }

            switch(currentWeather)
            {
                case ElementalWeather.Rainstorm:
                    if(card1.ElementType == ElementType.Water) damage1 *= 1.2;
                    if(card1.ElementType == ElementType.Fire) damage1 *= 0.8;
                    if(card2.ElementType == ElementType.Water) damage2 *= 1.2;
                    if(card2.ElementType == ElementType.Fire) damage2 *= 0.8;
                    break;

                case ElementalWeather.Heatwave:
                    if(card1.ElementType == ElementType.Fire) damage1 *= 1.2;
                    if(card1.ElementType == ElementType.Water) damage1 *= 0.8;
                    if(card2.ElementType == ElementType.Fire) damage2 *= 1.2;
                    if(card2.ElementType == ElementType.Water) damage2 *= 0.8;
                    break;

                case ElementalWeather.Windstorm:
                    if(card1.CardType == CardType.Spell) damage1 *= 1.1;
                    if(card2.CardType == CardType.Spell) damage2 *= 1.1;
                    if(card1.CardType == CardType.Monster) damage1 *= 0.9;
                    if(card2.CardType == CardType.Monster) damage2 *= 0.9;
                    break;
            }
            if(card1.CardType == CardType.Spell || card2.CardType == CardType.Spell)
            {
                //Water -> Fire
                if(card1.ElementType == ElementType.Water && card2.ElementType == ElementType.Fire)
                    damage1 *= 2;
                if(card1.ElementType == ElementType.Fire && card2.ElementType == ElementType.Water)
                    damage1 *= 0.5;
                if(card2.ElementType == ElementType.Water && card1.ElementType == ElementType.Fire)
                    damage2 *= 2;
                if(card2.ElementType == ElementType.Fire && card1.ElementType == ElementType.Water)
                    damage2 *= 0.5;
                //Fire -> Normal
                if(card1.ElementType == ElementType.Fire && card2.ElementType == ElementType.Normal)
                    damage1 *= 2;
                if(card1.ElementType == ElementType.Normal && card2.ElementType == ElementType.Fire)
                    damage1 *= 0.5;
                if(card2.ElementType == ElementType.Fire && card1.ElementType == ElementType.Normal)
                    damage2 *= 2;
                if(card2.ElementType == ElementType.Normal && card1.ElementType == ElementType.Fire)
                    damage2 *= 0.5;
                //Normal -> Water
                if(card1.ElementType == ElementType.Normal && card2.ElementType == ElementType.Water)
                    damage1 *= 2;
                if(card1.ElementType == ElementType.Water && card2.ElementType == ElementType.Normal)
                    damage1 *= 0.5;
                if(card2.ElementType == ElementType.Normal && card1.ElementType == ElementType.Water)
                    damage2 *= 2;
                if(card2.ElementType == ElementType.Water && card1.ElementType == ElementType.Normal)
                    damage2 *= 0.5;
            }

            if(damage1 > damage2)
                return new List<int> { 1, (int)damage1, (int)damage2 }; ; 
            if(damage1 < damage2)
                return new List<int> { 2, (int)damage1, (int)damage2 }; ;  
            return new List<int> { 0, (int)damage1, (int)damage2 }; ;      
        }
        private ElementalWeather GetRandomWeatherEffect()
        {
            Random random = new Random();
            return (ElementalWeather)random.Next(Enum.GetValues(typeof(ElementalWeather)).Length);
        }
        internal void ApplyMonsterSynergyBonus(Deck deck)
        {
            deck.Cards
                .Where(c => c.CardType == CardType.Monster)
                .ToList()
                .ForEach(c => c.ResetDamage());

            string[] keywords = { "Goblin", "Troll", "Elf" };

            foreach(var keyword in keywords)
            {
                var matchingCards = deck.Cards
                    .Where(c => c.CardType == CardType.Monster && c.Name.Contains(keyword))
                    .ToList();

                if(matchingCards.Count > 1) // Apply bonus if more than one exists
                {
                    matchingCards.ForEach(c => c.Damage = (int)(c.Damage * 1.1));
                }
            }
        }


    }
}
