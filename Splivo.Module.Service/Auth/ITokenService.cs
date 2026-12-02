using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Service.Auth
{
    /// <summary>Issues, rotates and revokes access/refresh token pairs (sessions).</summary>
    public interface ITokenService
    {
        /// <summary>Starts a new session. Also saves any pending changes to <paramref name="user"/>.</summary>
        Task<AuthResponseDto> IssueAsync(User user, ClientContext client, CancellationToken cancellationToken = default);

        /// <summary>Exchanges a refresh token for a new pair; the old refresh token stops working.</summary>
        Task<AuthResponseDto> RefreshAsync(string refreshToken, ClientContext client, CancellationToken cancellationToken = default);

        /// <summary>Ends one session. Unknown or already-revoked tokens are ignored.</summary>
        Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);

        /// <summary>Ends every session of the user (logout everywhere).</summary>
        Task RevokeAllAsync(long userId, CancellationToken cancellationToken = default);
    }
}
