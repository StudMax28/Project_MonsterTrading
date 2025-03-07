using Npgsql;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal class CardsRepository : ICardsRepository
    {
        private readonly string _connectionString;
        public CardsRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddCard(Card card)
        {
            try
            {
                if (card == null)
                    throw new ArgumentNullException("No Card attached!");

                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"INSERT INTO cards (cardid, name, element, type, damage, rarity, createdat) 
                                                VALUES (@cardid, @name, @element, @type, @attack, @rarity, @createdat)";
                        command.Parameters.AddWithValue("cardid", card.Id);
                        command.Parameters.AddWithValue("name", card.Name);
                        command.Parameters.AddWithValue("element", (int)card.ElementType);
                        command.Parameters.AddWithValue("type", (int)card.CardType);
                        command.Parameters.AddWithValue("attack", card.Damage);
                        command.Parameters.AddWithValue("rarity", (int)card.Rarity);
                        command.Parameters.AddWithValue("createdat", card.CreatedAT);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler AddCard");
            }
        }

        public List<Card> GetRandomCards(int count)
        {
            try
            {
                var cards = new List<Card>();

                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"SELECT cardid, name, element, type, damage, rarity FROM cards ORDER BY RANDOM() LIMIT @count";
                        command.Parameters.AddWithValue("count", count);

                        using (IDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cards.Add(new Card(
                                    reader.GetGuid(0),
                                    reader.GetString(1),
                                    reader.GetInt32(2),
                                    reader.GetInt32(3),
                                    reader.GetInt32(4),
                                    reader.GetInt32(5)
                                ));
                            }
                        }
                    }
                }
                return cards;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetRandomCards");
            }
        }
        public Card? GetCardById(Guid cardId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand cardCommand = new NpgsqlCommand())
                    {
                        cardCommand.Connection = connection;
                        cardCommand.CommandText = @"SELECT cardid, name, element, type, damage, rarity, createdat
                                        FROM cards
                                        WHERE cardid = @cardid";
                        cardCommand.Parameters.AddWithValue("cardid", cardId);

                        using (IDataReader cardReader = cardCommand.ExecuteReader())
                        {
                            if (cardReader.Read())
                            {
                                return new Card(
                                    cardReader.GetGuid(0),
                                    cardReader.GetString(1),
                                    cardReader.GetInt32(2),
                                    cardReader.GetInt32(3),
                                    cardReader.GetInt32(4),
                                    cardReader.GetInt32(5),
                                    cardReader.GetDateTime(6)
                                );
                            }
                        }
                    }
                    return null;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetCardById");
            }
        }

    }
}
  

