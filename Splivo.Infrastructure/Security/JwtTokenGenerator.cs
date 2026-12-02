using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Splivo.Infrastructure.Security
{
    public sealed class JwtTokenGenerator(IOptions<JwtOptions> options, TimeProvider timeProvider)
        : IJwtTokenGenerator
    {
        private readonly JsonWebTokenHandler _handler = new();
        private readonly JwtOptions _options = options.Value;

        public AccessToken CreateAccessToken(long userId, string email, string name, IEnumerable<string> roles)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var expiresAt = now.AddMinutes(_options.AccessTokenLifetimeMinutes);

            var identity = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Name, name),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
            ]);
            identity.AddClaims(roles.Select(r => new Claim(AuthClaimTypes.Role, r)));

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _options.Issuer,
                Audience = _options.Audience,
                Subject = identity,
                IssuedAt = now,
                NotBefore = now,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(
                    CreateSigningKey(_options.SigningKey), SecurityAlgorithms.HmacSha256)
            };

            return new AccessToken(_handler.CreateToken(descriptor), expiresAt);
        }

        internal static SymmetricSecurityKey CreateSigningKey(string key) =>
            new(Encoding.UTF8.GetBytes(key));
    }
}
