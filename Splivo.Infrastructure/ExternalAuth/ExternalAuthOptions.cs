namespace Splivo.Infrastructure.ExternalAuth
{
    public sealed class ExternalAuthOptions
    {
        public const string SectionName = "Authentication:External";

        public OidcProviderSettings Google { get; set; } = new();
        public OidcProviderSettings Apple { get; set; } = new();
        public FacebookSettings Facebook { get; set; } = new();

        public sealed class OidcProviderSettings
        {
            /// <summary>
            /// Every client ID allowed as the token audience. Include each platform:
            /// Google = Web/iOS/Android OAuth client IDs; Apple = Services ID (web) and bundle ID (iOS).
            /// </summary>
            public string[] ClientIds { get; set; } = [];
        }

        public sealed class FacebookSettings
        {
            public string? AppId { get; set; }
            public string? AppSecret { get; set; }
            public string GraphApiVersion { get; set; } = "v23.0";
        }
    }
}
