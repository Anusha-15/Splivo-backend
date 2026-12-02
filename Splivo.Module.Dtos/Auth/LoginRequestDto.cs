using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;

        /// <summary>Optional label for the session, e.g. "iPhone 15" or "Chrome on Windows".</summary>
        [StringLength(200)]
        public string? DeviceName { get; set; }
    }
}
