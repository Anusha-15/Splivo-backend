using Splivo.Module.Data.Models;

namespace Splivo.Module.Service.Account
{
    /// <summary>Single-use email tokens (verification and password reset).</summary>
    public interface IUserTokenService
    {
        /// <summary>
        /// Creates and saves a new token, invalidating any earlier unused token for the same purpose.
        /// </summary>
        /// <returns>The raw token to send to the user. It is not stored anywhere.</returns>
        Task<string> CreateAsync(long userId, UserTokenPurpose purpose, TimeSpan lifetime,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates the token and marks it used. The caller must save changes, so consuming the
        /// token and applying its effect are committed together.
        /// </summary>
        Task<bool> TryConsumeAsync(long userId, UserTokenPurpose purpose, string token,
            CancellationToken cancellationToken = default);
    }
}
