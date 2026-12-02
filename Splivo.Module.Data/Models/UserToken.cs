using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Data.Models;

public enum UserTokenPurpose
{
    EmailVerification = 1,
    PasswordReset = 2
}

/// <summary>Single-use, expiring token sent by email. Only the SHA-256 hash is stored.</summary>
public class UserToken : EntityBase
{
    public long UserId { get; set; }

    public User User { get; set; } = null!;

    public UserTokenPurpose Purpose { get; set; }

    [Required, StringLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresOn { get; set; }

    public DateTime? UsedOn { get; set; }
}
