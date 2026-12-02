using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Data.Models;

public class User : EntityBase
{
    [Required, StringLength(450)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Always stored trimmed and lower-cased.</summary>
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }

    /// <summary>Null for accounts that only sign in with a social provider.</summary>
    public string? PasswordHash { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    /// <summary>Storage key of an uploaded picture. Takes precedence over <see cref="ProfilePictureUrl"/>.</summary>
    [StringLength(512)]
    public string? ProfilePictureKey { get; set; }

    /// <summary>External picture URL (e.g. from Google/Facebook) when nothing was uploaded.</summary>
    [StringLength(2048)]
    public string? ProfilePictureUrl { get; set; }

    public DateTime? LastLoginOn { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsSocialLogin { get; set; } = false;
    public string? FirebaseId { get; set; }
    public string? SocialLoginApp { get; set; }

    /// <summary>Provider used to create the account. See <c>Splivo.Infrastructure.Models.LoginProvider</c>.</summary>
    public int LoginVia { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public ICollection<UserExternalLogin> ExternalLogins { get; set; } = new List<UserExternalLogin>();
}
