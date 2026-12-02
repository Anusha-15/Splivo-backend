using Splivo.Module.Data.Models;
using Splivo.Module.Dtos.Auth;
using Splivo.Module.Dtos.Profile;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Service.Account
{
    /// <summary>Email verification and password management.</summary>
    public interface IAccountService
    {
        Task SendEmailVerificationAsync(User user, CancellationToken cancellationToken = default);

        /// <summary>Always succeeds so callers cannot learn which emails are registered.</summary>
        Task ResendEmailVerificationAsync(string email, CancellationToken cancellationToken = default);

        Task VerifyEmailAsync(VerifyEmailRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>Always succeeds so callers cannot learn which emails are registered.</summary>
        Task ForgotPasswordAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>Sets a new password and signs the user out of every device.</summary>
        Task ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default);

        /// <summary>Changes (or, for social-only accounts, sets) the password, ends all other sessions and returns a new one.</summary>
        Task<AuthResponseDto> ChangePasswordAsync(long userId, ChangePasswordRequestDto request, ClientContext client,
            CancellationToken cancellationToken = default);
    }
}
