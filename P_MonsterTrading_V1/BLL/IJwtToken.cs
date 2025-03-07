using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    internal interface IJwtToken
    {  
        public static abstract string GenerateToken(string username);
        public static abstract bool ValidateToken(string token, string storedToken);
    }
}
