using Server.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using NpgsqlTypes;
using System.Drawing;

namespace Server.DAL
{
    internal class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(string connectionString) 
        {
            _connectionString = connectionString;
        }

        public void CreateUser(User user)
        {
                        
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString)) 
                {                
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"INSERT INTO users(username, password, token, tokenexpireat, elorating, createdat, coins) VALUES (@username, @password, @token, @tokenexpireat, @elo, @createdat, @coins)";
                        command.Connection = connection;
                        command.Parameters.AddWithValue("username", user.Username);
                        command.Parameters.AddWithValue("password", user.Password);
                        command.Parameters.AddWithValue("elo", user.Elo);
                        command.Parameters.AddWithValue("coins", user.Coins);
                        command.Parameters.AddWithValue("token", user.Token);
                        command.Parameters.AddWithValue("tokenexpireat", user.TokenExpireAt);
                        command.Parameters.AddWithValue("createdat", user.CreatedAt);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler CreateUser");
            }
        }
        public User? Authenticate(string token)
        {
            try
            {
                if (token == null) 
                    throw new ArgumentNullException("Token ist null aber ich weiß nicht warum");
           
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"SELECT userid, username, password, token, tokenexpireat, elorating,  createdat, coins, bio, image, gamesplayed, name FROM users WHERE token = @token";
                        command.Connection = connection;
                        command.Parameters.AddWithValue("token", token);
                        using (IDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User(
                                    reader.GetGuid(0),
                                    reader.GetString(1),
                                    reader.GetString(2),
                                    reader.GetString(3),
                                    reader.GetDateTime(4),
                                    reader.GetInt32(5),
                                    reader.GetDateTime(6),
                                    reader.GetInt32(7),
                                    reader.IsDBNull(8) ? null : reader.GetString(8),
                                    reader.IsDBNull(9) ? null : reader.GetString(9),
                                    reader.GetInt32(10),
                                    reader.IsDBNull(11) ? null : reader.GetString(11)
                                );
                            }
                        }
                    }
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler Authenication");
            }
        }
        public User? GetUserBasic(string username)
        {
            
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"SELECT userid, username, password, token, tokenexpireat, elorating, createdat, coins, bio, image, gamesplayed, name
                                                FROM users
                                                WHERE username = @username";

                        command.Connection = connection;
                        command.Parameters.AddWithValue("username", username);

                        using (IDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                return new User(
                                    reader.GetGuid(0),
                                    reader.GetString(1),
                                    reader.GetString(2),
                                    reader.GetString(3),
                                    reader.GetDateTime(4),
                                    reader.GetInt32(5),
                                    reader.GetDateTime(6),
                                    reader.GetInt32(7),
                                    reader.IsDBNull(8) ? null : reader.GetString(8),
                                    reader.IsDBNull(9) ? null : reader.GetString(9),
                                    reader.GetInt32(10),
                                    reader.IsDBNull(11) ? null : reader.GetString(11)
                                );
                            }
                        }
                    }
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetUserBasics");
            }
        }
        public List<User> GetAllUser()
        {
            try
            {
                List<User> users = new List<User>();

                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"SELECT username, elorating, createdat, gamesplayed FROM users ORDER BY elorating DESC";

                        command.Connection = connection;
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                users.Add(new User(
                                    Guid.NewGuid(),
                                    reader.GetString(0),
                                    "",
                                    "",
                                    null,
                                    reader.GetInt32(1),
                                    reader.GetDateTime(2),
                                    0,
                                    "",
                                    "",
                                    reader.GetInt32(3),
                                    ""
                                ));
                            }
                            return users;
                        }
                    }
                }
                return null;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetAllUser");
            }
        }

        public void DeleteUser(User user)
        {
            
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand command = new NpgsqlCommand())
                {
                    connection.Open();
                    command.CommandText = @"DELETE FROM users WHERE username = @username AND password = @password";
                    command.Connection = connection;
                    command.Parameters.AddWithValue("username", user.Username);
                    command.Parameters.AddWithValue("password", user.Password);
                    command.ExecuteNonQuery();
                }
            }
        }
        

        public void UpdateUser(User user, User updateduser)
        {
            
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"UPDATE users SET name = @name, bio = @bio, image = @image WHERE userid = @userid";
                        command.Connection = connection;
                        command.Parameters.AddWithValue("userid", user.UserID);
                        command.Parameters.AddWithValue("name", updateduser.Name);
                        command.Parameters.AddWithValue("bio", updateduser.Bio);
                        command.Parameters.AddWithValue("image", updateduser.Image);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler UpdateUser");
            }
        }
        public void UpdateToken(string username, string token, DateTime expiredat)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    using (NpgsqlCommand command = new NpgsqlCommand())
                    {
                        connection.Open();
                        command.CommandText = @"UPDATE users SET token = @token, tokenexpireat = @expireat WHERE username = @username";
                        command.Connection = connection;
                        command.Parameters.AddWithValue("username", username);
                        command.Parameters.AddWithValue("token", token);
                        command.Parameters.AddWithValue("expireat", expiredat);
                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler UpdateToken");
            }
        }
        public int GetUserCoins(Guid userId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"SELECT coins FROM users WHERE userid = @UserID";
                        command.Parameters.AddWithValue("UserID", userId);
                        using (IDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {

                                return reader.GetInt32(0);
                            
                            }
                        }
                    }
                }
                return -1;

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetUserCoins");
            }
        }

        public void UpdateUserCoins(Guid userId, int newCoinBalance)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand())
                    {
                        command.Connection = connection;
                        command.CommandText = @"UPDATE users SET coins = @Coins WHERE userid = @UserID";
                        command.Parameters.AddWithValue("Coins", newCoinBalance);
                        command.Parameters.AddWithValue("UserID", userId);

                        command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Fehler UpdateUserCoins");
            }
        }

        public void UpdateElo(Guid userId, int eloChange, int gamesplayed)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                using (var command = new NpgsqlCommand())
                {
                    command.Connection = connection;
                    command.CommandText = @"UPDATE users SET elorating = @EloChange, gamesplayed = @GamesPlayed WHERE UserID = @UserID";
                    command.Parameters.AddWithValue("EloChange", eloChange);
                    command.Parameters.AddWithValue("GamesPlayed", gamesplayed);
                    command.Parameters.AddWithValue("UserID", userId);

                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
