using MedSchedule.Application.Auth;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MedSchedule.Api.Auth
{
    public class TokenService(IConfiguration configuration) : ITokenService
    {
        public string GenerateToken(UserTokenInfo user)
        {
            var jwtSettings = configuration.GetSection("Jwt");
            var secretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("Jwt:SecretKey não configurada.");

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new("name", user.UserName)
            };

            claims.AddRange(user.Roles.Select(role => new Claim("role", role)));

            if (user.UserId.HasValue)
                claims.Add(new Claim("user_id", user.UserId.Value.ToString()));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "medschedule",
                audience: "medschedule",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
