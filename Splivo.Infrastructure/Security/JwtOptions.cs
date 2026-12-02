using System.ComponentModel.DataAnnotations;

namespace Splivo.Infrastructure.Security
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        /// <summary>HMAC-SHA256 key. Keep it out of source control (user-secrets / env vars).</summary>
        [Required, MinLength(32, ErrorMessage = "Jwt:SigningKey must be at least 32 characters.")]
        public string SigningKey { get; set; } = string.Empty;

        [Range(1, 1440)]
        public int AccessTokenLifetimeMinutes { get; set; } = 15;

        [Range(1, 365)]
        public int RefreshTokenLifetimeDays { get; set; } = 30;
    }
}
