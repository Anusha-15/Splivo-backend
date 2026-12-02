using Splivo.Infrastructure.Models;

namespace Splivo.Infrastructure.ExternalAuth
{
    /// <summary>Identity asserted by a social provider after its token was verified server-side.</summary>
    public sealed record ExternalUserInfo(
        string ProviderKey,
        string? Email,
        bool EmailVerified,
        string? Name,
        string? PictureUrl);

    /// <summary>
    /// Verifies a token that a Web or Mobile client obtained from a social provider's SDK.
    /// The API never trusts identity data sent by the client; it only trusts what it verifies here.
    /// </summary>
    public interface IExternalAuthValidator
    {
        LoginProvider Provider { get; }

        bool IsConfigured { get; }

        /// <returns>The verified identity, or <c>null</c> if the token is invalid.</returns>
        Task<ExternalUserInfo?> ValidateAsync(string token, CancellationToken cancellationToken = default);
    }
}
