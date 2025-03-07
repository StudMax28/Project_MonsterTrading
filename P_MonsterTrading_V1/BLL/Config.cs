using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.BLL
{
    public static class Config
    {
        public static readonly string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=mysecretpassword;Database=monstertrading";
    }
}
