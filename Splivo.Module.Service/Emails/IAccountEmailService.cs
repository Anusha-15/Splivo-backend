using Splivo.Module.Data.Models;

namespace Splivo.Module.Service.Emails
{
    public interface IAccountEmailService
    {
        Task SendEmailVerificationAsync(User user, string token, TimeSpan lifetime, CancellationToken cancellationToken = default);

        Task SendPasswordResetAsync(User user, string token, TimeSpan lifetime, CancellationToken cancellationToken = default);
    }
}
