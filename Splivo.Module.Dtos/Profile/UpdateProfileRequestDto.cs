using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Dtos.Profile
{
    public class UpdateProfileRequestDto
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(450, MinimumLength = 1, ErrorMessage = "Name cannot exceed 450 characters.")]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }
    }
}
