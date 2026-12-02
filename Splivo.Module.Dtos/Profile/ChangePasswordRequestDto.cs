using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Profile
{
    public class ChangePasswordRequestDto
    {
        /// <summary>Required when the account already has a password; omit for social-only accounts.</summary>
        [StringLength(100)]
        public string? CurrentPassword { get; set; }

        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be between 8 and 100 characters.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password and confirm password do not match.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DeviceName { get; set; }
    }
}
