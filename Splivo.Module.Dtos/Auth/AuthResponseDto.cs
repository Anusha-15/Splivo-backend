using Splivo.Module.Dtos.Profile;

namespace Splivo.Module.Dtos.Auth
{
    public class AuthResponseDto
    {
        public string TokenType { get; set; } = "Bearer";
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiresAt { get; set; }
        public UserProfileDto User { get; set; } = new();
    }
}
