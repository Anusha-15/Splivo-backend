using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure.Models;

namespace Splivo.Infrastructure.ExternalAuth
{
    /// <summary>Validates Google Sign-In ID tokens (Web, Android, iOS).</summary>
    public sealed class GoogleTokenValidator(
        IOptions<ExternalAuthOptions> options,
        ILogger<GoogleTokenValidator> logger)
        : OidcIdTokenValidator(
            "https://accounts.google.com/.well-known/openid-configuration",
            ["https://accounts.google.com", "accounts.google.com"],
            options.Value.Google.ClientIds,
            logger)
    {
        public override LoginProvider Provider => LoginProvider.Google;
    }
}
