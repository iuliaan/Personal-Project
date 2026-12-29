using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ProjectLogistiXX.Application.Abstraction.Auth;
using ProjectLogistiXX.Domain.Entities;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ProjectLogistiXX.Infrastructure.Security
{
    internal sealed class TokenProvider : ITokenProvider
    {
        private readonly IOptions<JwtOptions> _jwtOptions;
        private readonly TimeProvider _timeProvider;

        private readonly JsonWebTokenHandler _tokenHandler = new();

        public TokenProvider(IOptions<JwtOptions> jwtOptions, TimeProvider timeProvider)
        {
            _jwtOptions = jwtOptions;
            _timeProvider = timeProvider;
        }

        public AccessToken CreateAccessToken(User user)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var expires = now.Add(_jwtOptions.Value.AccessTokenLifetime);

            var claims = new List<Claim>
            {
               new(JwtRegisteredClaimNames.Sub, user.Id.Value.ToString()),
               new(JwtRegisteredClaimNames.UniqueName, user.Username),
               new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
               new("role", user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims);

            var security = new SecurityTokenDescriptor
            {
                Subject = identity,
                Issuer = _jwtOptions.Value.Issuer,
                Audience = _jwtOptions.Value.Audience,
                IssuedAt = now,
                NotBefore = now,
                Expires = expires,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Value.SecretKey)),
                    SecurityAlgorithms.HmacSha256)
            };

            return new AccessToken(
                _tokenHandler.CreateToken(security),
                expires
            );
        }

        public RefreshTokenValue CreateRefreshToken()
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var expiresAt = now.Add(_jwtOptions.Value.RefreshTokenLifetime);

            byte[] randomBytes = RandomNumberGenerator.GetBytes(64);
            string token = Base64UrlEncoder.Encode(randomBytes);
            string hash = HashRefreshToken(token);

            return new RefreshTokenValue(
                token,
                hash,
                expiresAt
            );

        }

        public string HashRefreshToken(string refreshToken)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));

            return Convert.ToHexString(hash);
        }
    }
}
