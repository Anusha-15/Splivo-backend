namespace Splivo.Module.Dtos.Profile
{
    public class UserProfileDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool HasPassword { get; set; }
        public string LoginProvider { get; set; } = string.Empty;
        public IReadOnlyList<string> Roles { get; set; } = [];
        public DateTime CreatedOn { get; set; }
    }
}
