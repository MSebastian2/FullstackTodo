using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Day2Afternoon.Infrastructure.Auth
{
    public static class AuthHelpers
    {
        public static string HashPassword(string password)
        {
            using var derive = new Rfc2898DeriveBytes(password, 16, 100_000, HashAlgorithmName.SHA256);
            var salt = derive.Salt;
            var key = derive.GetBytes(32);
            return Convert.ToBase64String(salt.Concat(key).ToArray());
        }

        public static bool VerifyPassword(string password, string stored)
        {
            var bytes = Convert.FromBase64String(stored);
            var salt = bytes[..16];
            var key = bytes[16..];
            using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var computed = derive.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(computed, key);
        }

        public static int? GetUserId(ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(sub, out var id) ? id : null;
        }

        public static string CreateJwt(int userId, string email, string issuer, string key)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
            };

            var creds = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer, audience: null, claims: claims,
                expires: DateTime.UtcNow.AddDays(7), signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
