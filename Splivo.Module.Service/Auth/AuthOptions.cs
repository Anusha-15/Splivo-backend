using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Service.Auth
{
    public sealed class AuthOptions
    {
        public const string SectionName = "Auth";

        /// <summary>Block password sign-in until the email address has been verified.</summary>
        public bool RequireConfirmedEmail { get; set; } = true;

        [Range(1, 168)]
        public int EmailVerificationTokenLifetimeHours { get; set; } = 24;

        [Range(5, 1440)]
        public int PasswordResetTokenLifetimeMinutes { get; set; } = 60;

        [Range(1, 20)]
        public int MaxProfilePictureSizeMb { get; set; } = 5;
    }
}
