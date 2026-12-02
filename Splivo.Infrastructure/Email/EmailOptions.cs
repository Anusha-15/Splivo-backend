namespace Splivo.Infrastructure.Email
{
    public sealed class EmailOptions
    {
        public const string SectionName = "Email";

        public string FromAddress { get; set; } = "no-reply@splivo.com";
        public string FromName { get; set; } = "Splivo";
        public SmtpSettings Smtp { get; set; } = new();

        public sealed class SmtpSettings
        {
            /// <summary>When empty, emails are not sent and are logged instead (development only).</summary>
            public string? Host { get; set; }
            public int Port { get; set; } = 587;
            public string? Username { get; set; }
            public string? Password { get; set; }
            public bool UseStartTls { get; set; } = true;
        }
    }
}
