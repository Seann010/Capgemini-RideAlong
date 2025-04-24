using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace RideAlong.Logic.Services
{
    public class JWTService
    {
        private readonly string secureKey;

        public JWTService()
        {
            secureKey = GenerateSecureKey();
        }

        private string GenerateSecureKey()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var key = new byte[32]; 
                rng.GetBytes(key);
                return Convert.ToBase64String(key);
            }
        }

        public string GenerateToken(string username, string role)
        {
            var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secureKey));
            var credentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: "SecureAPI",
                audience: "SecureAPI",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
