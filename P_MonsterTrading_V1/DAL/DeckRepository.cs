using Npgsql;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal class DeckRepository : IDeckRepository
    {
        private readonly string _connectionString;
        public DeckRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void SetUserDeck(Guid userId, List<Guid> deck)
        {
            
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"INSERT INTO decks (userid, card1, card2, card3, card4) 
                                            VALUES (@userid, @card1, @card2, @card3, @card4)
                                            ON CONFLICT (UserID) DO UPDATE 
                                            SET card1 = EXCLUDED.card1, card2 = EXCLUDED.card2, card3 = EXCLUDED.card3, card4 = EXCLUDED.card4";
                    command.Parameters.AddWithValue("userid", userId);
                    command.Parameters.AddWithValue("card1", deck[0]);
                    command.Parameters.AddWithValue("card2", deck[1]);
                    command.Parameters.AddWithValue("card3", deck[2]);
                    command.Parameters.AddWithValue("card4", deck[3]);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Guid>? GetUserDeck(Guid userId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT card1, card2, card3, card4 FROM decks WHERE userid = @userid";
                    command.Parameters.AddWithValue("userid", userId);

                    using (IDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var cards = new List<Guid>();
                            for (int i = 0; i < 4; i++)
                            {
                                cards.Add(reader.GetGuid(i));
                            }
                            return cards;
                        }
                    }
                }
            }
            return null;
        }
    }
}
