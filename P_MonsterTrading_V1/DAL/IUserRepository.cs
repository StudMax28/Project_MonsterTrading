using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.DAL
{
    internal interface IUserRepository
    {
        public void CreateUser(Models.User user);
        public void UpdateUser(Models.User user, User updateduser);
        public void DeleteUser(Models.User user);
        public User? GetUserBasic(string username);
        public User? Authenticate(string token);
        public void UpdateToken(string username, string token, DateTime expiredat);
        int GetUserCoins(Guid userId);
        void UpdateUserCoins(Guid userId, int newCoinBalance);
        void UpdateElo(Guid userId, int eloChange, int gamesplayed);
        public List<User> GetAllUser();
    }
}
