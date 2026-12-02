using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required(ErrorMessage = "Refresh token is required.")]
        [StringLength(256)]
        public string RefreshToken { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DeviceName { get; set; }
    }
}
