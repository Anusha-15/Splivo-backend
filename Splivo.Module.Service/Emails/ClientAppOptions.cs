namespace Splivo.Module.Service.Emails
{
    /// <summary>
    /// Where links in emails point. Use an https URL on your web domain and register it as an
    /// iOS Universal Link / Android App Link so the same link opens the mobile app when installed.
    /// </summary>
    public sealed class ClientAppOptions
    {
        public const string SectionName = "ClientApp";

        public string AppName { get; set; } = "Splivo";
        public string WebBaseUrl { get; set; } = "http://localhost:3000";
        public string VerifyEmailPath { get; set; } = "/verify-email";
        public string ResetPasswordPath { get; set; } = "/reset-password";
    }
}
