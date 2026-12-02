using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure.Models;

namespace Splivo.Infrastructure.ExternalAuth
{
    /// <summary>
    /// Validates "Sign in with Apple" identity tokens. Apple never puts the user's name in the
    /// token (the client receives it only on first sign-in), so the client passes it separately.
    /// </summary>
    public sealed class AppleTokenValidator(
        IOptions<ExternalAuthOptions> options,
        ILogger<AppleTokenValidator> logger)
        : OidcIdTokenValidator(
            "https://appleid.apple.com/.well-known/openid-configuration",
            ["https://appleid.apple.com"],
            options.Value.Apple.ClientIds,
            logger)
    {
        public override LoginProvider Provider => LoginProvider.Apple;
    }
}
