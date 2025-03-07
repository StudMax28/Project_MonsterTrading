using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IUserService
    {
        public string? Login(string username, string password);
        public string? Register(string username, string password);
        public User? Authenticate(string token);
        public List<User> GetScoreboard(string token);
        public void UpdateUser(User updatedUser, string username, string token);
        public void UpdateUserCoins(Guid userid, int newcoins);
        public User? GetUser(string username, string token);
        public User GetUserStats(string token);
        public void UpdateElo(Guid userid, int updatedelo, int gamesplayed);
    }
}
