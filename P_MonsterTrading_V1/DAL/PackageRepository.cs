using Newtonsoft.Json.Linq;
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
    internal class PackageRepository : IPackageRepository
    {
        private readonly string _connectionString;
        public PackageRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void CreatePackage(Package package)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand command = new NpgsqlCommand())
                {
                    connection.Open();
                    command.CommandText = @"INSERT INTO packages (Card1, Card2, Card3, Card4, Card5) VALUES (@Card1, @Card2, @Card3, @Card4, @Card5)";
                    command.Connection = connection;
                    command.Parameters.AddWithValue("@Card1", package.PackageCards[0].Id);
                    command.Parameters.AddWithValue("@Card2", package.PackageCards[1].Id);
                    command.Parameters.AddWithValue("@Card3", package.PackageCards[2].Id);
                    command.Parameters.AddWithValue("@Card4", package.PackageCards[3].Id);
                    command.Parameters.AddWithValue("@Card5", package.PackageCards[4].Id);

                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Guid> GetPackage()
        {
            try { 
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    using (NpgsqlCommand cardCommand = new NpgsqlCommand())
                    {
                        cardCommand.Connection = connection;
                        cardCommand.CommandText = @"SELECT packageid, card1, card2, card3, card4, card5 
                                                    FROM packages 
                                                    LIMIT 1";

                        using (IDataReader reader = cardCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new List<Guid> {
                                        reader.GetGuid(0),  
                                        reader.GetGuid(1), 
                                        reader.GetGuid(2), 
                                        reader.GetGuid(3),
                                        reader.GetGuid(4), 
                                        reader.GetGuid(5)  
                                };
                            }
                        }
                    }
                    return null; 
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fehler GetPackages");
            }
        }

        public void DeletePackage(Guid packageId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                using (NpgsqlCommand command = new NpgsqlCommand())
                {
                    connection.Open();
                    command.CommandText = @"DELETE FROM packages WHERE packageid = @packageid";
                    command.Connection = connection;
                    command.Parameters.AddWithValue("packageid", packageId);
                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
