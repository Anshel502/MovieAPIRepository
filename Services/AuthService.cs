using Microsoft.IdentityModel.Tokens;
using MovieStoreApi.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MovieStoreApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            if (loginDto.Username != "admin" || loginDto.Password != "Admin123!")
            {
                return Task.FromResult<AuthResponseDto?>(null);
            }

            var jwtSection = _configuration.GetSection("Jwt");
            var key = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key no configurado.");
            var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer no configurado.");
            var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience no configurado.");
            var expireMinutes = int.TryParse(jwtSection["ExpireMinutes"], out var mins) ? mins : 60;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, loginDto.Username),
                new Claim(ClaimTypes.Name, loginDto.Username),
                new Claim(ClaimTypes.Role, "Administrator"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var expiration = DateTime.UtcNow.AddMinutes(expireMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            var response = new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiration,
                Username = loginDto.Username
            };

            return Task.FromResult<AuthResponseDto?>(response);
        }
    }
}
