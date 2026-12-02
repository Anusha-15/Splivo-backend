using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Splivo.Infrastructure.Models;

namespace Splivo.Infrastructure.ExternalAuth
{
    /// <summary>
    /// Validates an OpenID Connect ID token (signature via the provider's published JWKS,
    /// issuer, audience and lifetime). Signing keys are cached and refreshed automatically.
    /// Register implementations as singletons so the key cache is shared.
    /// </summary>
    public abstract class OidcIdTokenValidator : IExternalAuthValidator
    {
        private readonly ConfigurationManager<OpenIdConnectConfiguration> _configurationManager;
        private readonly JsonWebTokenHandler _handler = new();
        private readonly ILogger _logger;
        private readonly IReadOnlyCollection<string> _audiences;
        private readonly IReadOnlyCollection<string> _issuers;

        protected OidcIdTokenValidator(
            string metadataAddress,
            IReadOnlyCollection<string> validIssuers,
            IReadOnlyCollection<string> validAudiences,
            ILogger logger)
        {
            _configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                metadataAddress,
                new OpenIdConnectConfigurationRetriever(),
                new HttpDocumentRetriever { RequireHttps = true });
            _issuers = validIssuers;
            _audiences = validAudiences.Where(a => !string.IsNullOrWhiteSpace(a)).ToArray();
            _logger = logger;
        }

        public abstract LoginProvider Provider { get; }

        public bool IsConfigured => _audiences.Count > 0;

        public async Task<ExternalUserInfo?> ValidateAsync(string token, CancellationToken cancellationToken = default)
        {
            var result = await ValidateCoreAsync(token, cancellationToken);

            // Provider may have rotated its keys since we cached them: refresh once and retry.
            if (!result.IsValid && result.Exception is SecurityTokenSignatureKeyNotFoundException)
            {
                _configurationManager.RequestRefresh();
                result = await ValidateCoreAsync(token, cancellationToken);
            }

            if (!result.IsValid)
            {
                _logger.LogInformation("{Provider} ID token rejected: {Reason}",
                    Provider, result.Exception?.GetType().Name);
                return null;
            }

            return Map(result.ClaimsIdentity);
        }

        protected virtual ExternalUserInfo Map(ClaimsIdentity identity)
        {
            var subject = identity.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                          ?? throw new SecurityTokenException("Token has no subject.");

            return new ExternalUserInfo(
                subject,
                identity.FindFirst(JwtRegisteredClaimNames.Email)?.Value,
                bool.TryParse(identity.FindFirst("email_verified")?.Value, out var verified) && verified,
                identity.FindFirst(JwtRegisteredClaimNames.Name)?.Value,
                identity.FindFirst("picture")?.Value);
        }

        private async Task<TokenValidationResult> ValidateCoreAsync(string token, CancellationToken cancellationToken)
        {
            var configuration = await _configurationManager.GetConfigurationAsync(cancellationToken);

            return await _handler.ValidateTokenAsync(token, new TokenValidationParameters
            {
                ValidIssuers = _issuers,
                ValidAudiences = _audiences,
                IssuerSigningKeys = configuration.SigningKeys,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                RequireSignedTokens = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            });
        }
    }
}
