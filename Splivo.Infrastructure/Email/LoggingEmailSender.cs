using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Splivo.Infrastructure.Email
{
    /// <summary>
    /// Fallback used when no SMTP host is configured. In Development the email body
    /// (with its links) is logged so the flows can be tested. In other environments the body
    /// is never logged because it contains one-time tokens.
    /// </summary>
    public sealed class LoggingEmailSender(IHostEnvironment environment, ILogger<LoggingEmailSender> logger)
        : IEmailSender
    {
        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            if (environment.IsDevelopment())
            {
                logger.LogInformation(
                    "SMTP not configured. Email to {To} | Subject: {Subject}{NewLine}{Body}",
                    message.To, message.Subject, Environment.NewLine, message.HtmlBody);
            }
            else
            {
                logger.LogError(
                    "SMTP not configured (Email:Smtp:Host). Email '{Subject}' was NOT sent.",
                    message.Subject);
            }

            return Task.CompletedTask;
        }
    }
}
