using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SrrEdu.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(Guid userId, string phone)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("paymanfintechsolutionltd_@1234567890")
            );

            var token = new JwtSecurityToken(
                issuer: "https://srredu.in",
                audience: "https://srredu.in",
                claims: new[]
                {
                    new Claim("uid", userId.ToString()),
                    new Claim("phone", phone)
                },
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

    }
}
