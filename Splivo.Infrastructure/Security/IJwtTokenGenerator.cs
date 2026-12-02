namespace Splivo.Infrastructure.Security
{
    public sealed record AccessToken(string Token, DateTime ExpiresAt);

    public interface IJwtTokenGenerator
    {
        AccessToken CreateAccessToken(long userId, string email, string name, IEnumerable<string> roles);
    }
}
