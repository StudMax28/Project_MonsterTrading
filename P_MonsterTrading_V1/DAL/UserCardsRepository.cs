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
    internal class UserCardsRepository : IUserCardsRepository
    {
        private readonly string _connectionString;
        public UserCardsRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddCardsToUser(Guid userId, List<Guid> cards)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction()) 
                {
                    foreach (var card in cards)
                    {
                        using (var command = new NpgsqlCommand("INSERT INTO usercards (userid, cardid) VALUES (@userid, @cardid)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("userid", userId);
                            command.Parameters.AddWithValue("cardid", card);
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit(); 
                }
            }
        }

        public List<Guid> GetUserCards(Guid userId)
        {
            var cards = new List<Guid>();

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT cardid FROM usercards WHERE userid = @UserID";
                    command.Parameters.AddWithValue("UserID", userId);

                    using (IDataReader reader = command.ExecuteReader())
                    {
                        
                        while (reader.Read())
                        {
                            
                            cards.Add(reader.GetGuid(0));
                        }
                    }
                }
            }
            return cards;
        }
        public Guid? GetCardById(Guid userid, Guid cardId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"SELECT cardid
                                            FROM usercards                                             
                                            WHERE cardid = @CardID AND userid = @UserID";
                    command.Parameters.AddWithValue("CardID", cardId);
                    command.Parameters.AddWithValue("UserID", userid);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetGuid(0);
                        }
                    }
                }
            }
            return null;
        }
        public void TransferCard(Guid fromUserId, Guid cardId, Guid toUserId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"UPDATE usercards 
                                            SET userid = @ToUser, acquiredat = @NewTime
                                            WHERE userid = @FromUser AND cardid = @CardID";
                    command.Parameters.AddWithValue("FromUser", fromUserId);
                    command.Parameters.AddWithValue("ToUser", toUserId);
                    command.Parameters.AddWithValue("CardID", cardId);
                    command.Parameters.AddWithValue("NewTime", DateTime.Now);
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new InvalidOperationException("Card transfer failed. Card might not belong to the user.");
                    }
                }
            }
        }
    }
}
