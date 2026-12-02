using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Data.Models;

/// <summary>
/// A long-lived refresh token. Only the SHA-256 hash is stored. Tokens are rotated on
/// every use; <see cref="ReplacedByTokenHash"/> lets us detect reuse of a stolen token.
/// </summary>
public class RefreshToken : EntityBase
{
    public long UserId { get; set; }

    public User User { get; set; } = null!;

    [Required, StringLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresOn { get; set; }

    public DateTime? RevokedOn { get; set; }

    [StringLength(64)]
    public string? ReplacedByTokenHash { get; set; }

    [StringLength(64)]
    public string? CreatedByIp { get; set; }

    /// <summary>Optional client label, e.g. "iPhone 15" or "Chrome on Windows".</summary>
    [StringLength(200)]
    public string? DeviceName { get; set; }

    /// <summary>Optimistic concurrency token (mapped to PostgreSQL xmin) so a token can only be rotated once.</summary>
    [Timestamp]
    public uint Version { get; set; }

    public bool IsActive(DateTime utcNow) => RevokedOn is null && ExpiresOn > utcNow;
}
