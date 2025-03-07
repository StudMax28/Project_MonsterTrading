using Npgsql;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal class TradeRepository : ITradeRepository
    {
        private readonly string _connectionString;
        public TradeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void CreateTrade(Trade trade)
        {
                Console.WriteLine("TradeID: " + trade.Id);
                Console.WriteLine("RequesterID: " + trade.RequesterID);
                Console.WriteLine("OfferedCardID: " + trade.CardToTrade);
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"INSERT INTO trades (tradeid, requesterid, offeredcardid, type, mindamage, status, createdat) VALUES (@TradeID, @RequesterID, @OfferedCardID, @RequiredType, @MinDamage, @Status, @CreateDat)";
                        command.Parameters.AddWithValue("TradeID", trade.Id).NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Uuid;
                        command.Parameters.AddWithValue("RequesterID", trade.RequesterID).NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Uuid;
                        command.Parameters.AddWithValue("OfferedCardID", trade.CardToTrade).NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Uuid;
                        command.Parameters.AddWithValue("RequiredType", (int)trade.Type);
                        command.Parameters.AddWithValue("MinDamage", trade.MinimumDamage);
                        command.Parameters.AddWithValue("Status", (int)trade.Status);
                        command.Parameters.AddWithValue("CreateDat", trade.CreatedAt);
                        command.ExecuteNonQuery();
                    }
                }
                //INSERT INTO trades(tradeid, requesterid, offeredcardid, type, mindamage, status, createdat) VALUES('6cd85277-4590-49d4-b0cf-ba0a921faad0','ce17f759-9f34-4e20-b9d0-ac06ab2c10ff','1cb6ab86-bdb2-47e5-b6e4-68c5ab389334',0,15,1,'2025-03-07 00:00:00');

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler CreateTrade");
            }
        }
        public Trade GetTradeById(Guid tradeId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(@"SELECT * FROM trades WHERE tradeid = @TradeID", connection))
                    {
                        command.Parameters.AddWithValue("TradeID", tradeId);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Trade(
                                    reader.GetGuid(0),  
                                    reader.GetGuid(1),  
                                    reader.GetGuid(3),  
                                    (CardType)reader.GetInt32(4),  
                                    reader.GetInt32(6),  
                                    (TradeStatus)reader.GetInt32(7),  
                                    reader.GetDateTime(8),  
                                    reader.IsDBNull(2) ? (Guid?)null : reader.GetGuid(2), 
                                    reader.IsDBNull(5) ? (ElementType?)null : (ElementType)reader.GetInt32(5)  
                                );
                            }
                        }
                    }
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetTradeById");
            }
        }
        public void UpdateTradeStatus(Guid tradeId, TradeStatus status, Guid receiverId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"UPDATE trades SET status = @Status, receiverid = @ReceiverID WHERE tradeid = @TradeID";
                        command.Parameters.AddWithValue("Status", (int)status);
                        command.Parameters.AddWithValue("ReceiverID", receiverId);
                        command.Parameters.AddWithValue("TradeID", tradeId);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler UpdateTradeStatus");
            }
        }
        public List<Trade> GetAllTrades()
        {
            try
            {
                List<Trade> trades = new List<Trade>();

                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(@"SELECT * FROM trades WHERE status = 0", connection)) 
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                trades.Add(new Trade(
                                        reader.GetGuid(0),  
                                        reader.GetGuid(1),  
                                        reader.GetGuid(3),  
                                        (CardType)reader.GetInt32(4),  
                                        reader.GetInt32(6),  
                                        (TradeStatus)reader.GetInt32(7),  
                                        reader.GetDateTime(8),  
                                        reader.IsDBNull(2) ? (Guid?)null : reader.GetGuid(2),  
                                        reader.IsDBNull(5) ? (ElementType?)null : (ElementType)reader.GetInt32(5) 
                                    ));
                            }
                        }
                    }
                }

                return trades;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetAllTrades");
            }
        }
        public void DeleteTrade(Guid tradeid)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"DELETE FROM trades WHERE tradeid = @TradeID";
                        command.Connection = connection;
                        command.Parameters.AddWithValue("TradeID", tradeid);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler DeleteTrade");
            }
        }


    }
}
