using Microsoft.IdentityModel.JsonWebTokens;

namespace Splivo.Infrastructure.Security
{
    /// <summary>Short JWT claim names. Inbound claim mapping is disabled, so these arrive unchanged.</summary>
    public static class AuthClaimTypes
    {
        public const string UserId = JwtRegisteredClaimNames.Sub;
        public const string Email = JwtRegisteredClaimNames.Email;
        public const string Name = JwtRegisteredClaimNames.Name;
        public const string Role = "role";
    }
}
