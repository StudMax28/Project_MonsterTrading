using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    internal class User
    {
        public Guid UserID { get; set; }

        //[JsonProperty("Name")]
        public string Username { get; set; }
        public string Password { get; set; }
        public int Elo { get; set; }
        public int Coins { get; set; }
        public Deck? Deck { get; set; }
        public string? Token { get; set; }
        public DateTime? TokenExpireAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Bio { get; set; }
        public string? Image { get; set; }
        public int GamesPlayed { get; set; }
        public string? Name { get; set; }


#pragma warning disable CS8618 // Ein Non-Nullable-Feld muss beim Beenden des Konstruktors einen Wert ungleich NULL enthalten. Fügen Sie ggf. den „erforderlichen“ Modifizierer hinzu, oder deklarieren Sie den Modifizierer als NULL-Werte zulassend.
        public User()
#pragma warning restore CS8618 // Ein Non-Nullable-Feld muss beim Beenden des Konstruktors einen Wert ungleich NULL enthalten. Fügen Sie ggf. den „erforderlichen“ Modifizierer hinzu, oder deklarieren Sie den Modifizierer als NULL-Werte zulassend.
        {
        }

        public User(Guid userid, string username, string password, string? token, DateTime? tokenexp, int elo, DateTime createdat, int coins, string? Bio, string? image, int gamesplayed, string? name)
        {
            this.UserID = userid;
            this.Username = username;
            this.Password = password;
            this.Elo = elo;
            this.Coins = coins;
            this.Token = token;
            this.TokenExpireAt = tokenexp;
            this.CreatedAt = createdat;
            this.Deck = null;
            this.Bio = Bio;
            this.Image = image;
            this.GamesPlayed = gamesplayed;
            this.Name = name;
        }
    }
}
