using System.ComponentModel.DataAnnotations;

namespace Splivo.Module.Data.Models;

/// <summary>Links a user to a social identity. One user can link several providers.</summary>
public class UserExternalLogin : EntityBase
{
    public long UserId { get; set; }

    public User User { get; set; } = null!;

    /// <summary>Provider name, e.g. "Google", "Apple", "Facebook".</summary>
    [Required, StringLength(50)]
    public string Provider { get; set; } = string.Empty;

    /// <summary>The provider's stable user identifier (the token "sub" / Facebook user id).</summary>
    [Required, StringLength(256)]
    public string ProviderKey { get; set; } = string.Empty;
}
