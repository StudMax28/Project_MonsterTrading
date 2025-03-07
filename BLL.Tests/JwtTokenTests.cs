using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using Server.BLL;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Tests
{
    public class JwtTokenTests
    {
        private const string SecretKey = "DeinSuperGeheimerKeyDerMindestens128BitsLangIst";

        [Fact]
        public void GenerateToken_ShouldReturnValidJwtToken()
        {
            string username = "TestUser";
            string token = JwtToken.GenerateToken(username);

            Assert.False(string.IsNullOrEmpty(token));

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(SecretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };

            var principal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);

            Assert.NotNull(validatedToken);
            Assert.Equal(username, principal.Identity.Name);
        }
    }
}
