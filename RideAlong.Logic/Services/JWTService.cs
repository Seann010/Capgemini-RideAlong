using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace RideAlong.Logic.Services
{
    public class JWTService
    {
        private readonly string secureKey;
        private string _issuer;
        private string _audience;
        public JWTService(IConfiguration config)
        {
            secureKey = config.GetSection("JwtSettings")["SecretKey"];
            _issuer = config.GetSection("JwtSettings")["Issuer"];
            _audience = config.GetSection("JwtSettings")["Audience"];
        }

        public string GenerateToken(string username, string email, string role)
        {
            var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secureKey));
            var credentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

