using System.Text.Encodings.Web;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Splivo.Infrastructure.Email;
using Splivo.Module.Data.Models;

namespace Splivo.Module.Service.Emails
{
    /// <summary>
    /// Builds account emails. Sending failures are logged rather than thrown, so a mail outage
    /// never fails registration; the user can request another email.
    /// </summary>
    public sealed class AccountEmailService(
        IEmailSender emailSender,
        IOptions<ClientAppOptions> options,
        ILogger<AccountEmailService> logger) : IAccountEmailService
    {
        private readonly ClientAppOptions _options = options.Value;

        public Task SendEmailVerificationAsync(User user, string token, TimeSpan lifetime,
            CancellationToken cancellationToken = default)
        {
            var link = BuildLink(_options.VerifyEmailPath, user.Email, token);
            var body = Layout(user.Name,
                $"Please confirm your email address to finish setting up your {Html(_options.AppName)} account.",
                link, "Verify email",
                $"This link expires in {Describe(lifetime)}. If you didn't create an account, you can ignore this email.");

            return TrySendAsync(new EmailMessage(user.Email, $"Verify your {_options.AppName} email", body),
                cancellationToken);
        }

        public Task SendPasswordResetAsync(User user, string token, TimeSpan lifetime,
            CancellationToken cancellationToken = default)
        {
            var link = BuildLink(_options.ResetPasswordPath, user.Email, token);
            var body = Layout(user.Name,
                "We received a request to reset your password.",
                link, "Reset password",
                $"This link expires in {Describe(lifetime)} and can be used once. " +
                "If you didn't request a reset, you can ignore this email; your password won't change.");

            return TrySendAsync(new EmailMessage(user.Email, $"Reset your {_options.AppName} password", body),
                cancellationToken);
        }

        private async Task TrySendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            try
            {
                await emailSender.SendAsync(message, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to send email '{Subject}'", message.Subject);
            }
        }

        private string BuildLink(string path, string email, string token) =>
            QueryHelpers.AddQueryString(
                _options.WebBaseUrl.TrimEnd('/') + path,
                new Dictionary<string, string?> { ["email"] = email, ["token"] = token });

        private static string Layout(string name, string intro, string link, string buttonText, string footer) =>
            $"""
             <p>Hi {Html(name)},</p>
             <p>{intro}</p>
             <p><a href="{Html(link)}" style="display:inline-block;padding:10px 18px;background:#1a7f64;color:#fff;text-decoration:none;border-radius:6px">{buttonText}</a></p>
             <p style="font-size:13px;color:#555">Or paste this link into your browser:<br>{Html(link)}</p>
             <p style="font-size:13px;color:#555">{footer}</p>
             """;

        private static string Html(string value) => HtmlEncoder.Default.Encode(value);

        private static string Describe(TimeSpan lifetime) =>
            lifetime.TotalHours >= 1 ? $"{lifetime.TotalHours:0} hour(s)" : $"{lifetime.TotalMinutes:0} minutes";
    }
}
