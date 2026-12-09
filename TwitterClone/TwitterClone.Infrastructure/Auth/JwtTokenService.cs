using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using TwitterClone.Application.DTOs;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Constants;

namespace TwitterClone.Infrastructure.Auth
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;
        private JsonWebTokenHandler _tokenHandler = new JsonWebTokenHandler();
        public JwtTokenService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }

        public (string, DateTime) GetToken(ResponseUserDto? user)
        {

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user?.Id.ToString() ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Email, user?.Email ?? string.Empty),
                //new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                
            };

            foreach (var role in user?.Roles ?? new List<string>())
            {
                claims.Add(new Claim(RoleNames.ClaimType, role));
            }

            foreach (var permission in user?.Permissions ?? new List<string>())
            {
                claims.Add(new Claim(PermissionNames.ClaimType, permission));
            }

            var signKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var expiry = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = _jwtSettings.Audience,
                Issuer = _jwtSettings.Issuer,

                Subject = new ClaimsIdentity(claims),
                Expires = expiry,
                SigningCredentials = new SigningCredentials(signKey, SecurityAlgorithms.HmacSha256)
            };

            var token = _tokenHandler.CreateToken(tokenDescriptor);

            return (token, expiry);
        }
    }
}
