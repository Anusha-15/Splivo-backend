using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Auth
{
    public class ResetPasswordRequestDto
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Token is required.")]
        [StringLength(256)]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password and confirm password do not match.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
