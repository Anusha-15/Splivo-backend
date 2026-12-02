using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Register;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Service.Auth
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto request, ClientContext client, CancellationToken cancellationToken = default);

        /// <summary>Signs in with Google, Apple or Facebook, creating or linking the account as needed.</summary>
        Task<AuthResponseDto> SocialLoginAsync(SocialLoginRequestDto request, ClientContext client, CancellationToken cancellationToken = default);

        Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, ClientContext client, CancellationToken cancellationToken = default);

        Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);

        Task LogoutAllAsync(long userId, CancellationToken cancellationToken = default);
    }
}
