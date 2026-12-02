using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    /// <summary>Used by forgot-password and resend-verification.</summary>
    public class EmailRequestDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;
    }
}
