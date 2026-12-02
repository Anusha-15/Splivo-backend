namespace Splivo.Infrastructure.Models
{
    /// <summary>How a user account authenticates. Persisted as <c>User.LoginVia</c>.</summary>
    public enum LoginProvider
    {
        Email = 0,
        Google = 1,
        Apple = 2,
        Facebook = 3
    }
}
