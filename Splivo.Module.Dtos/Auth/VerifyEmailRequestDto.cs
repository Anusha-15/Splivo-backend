using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    public class VerifyEmailRequestDto
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Token is required.")]
        [StringLength(256)]
        public string Token { get; set; } = string.Empty;
    }
}
