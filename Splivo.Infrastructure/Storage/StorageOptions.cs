namespace Splivo.Infrastructure.Storage
{
    public sealed class StorageOptions
    {
        public const string SectionName = "Storage";

        /// <summary>Folder for uploaded files, relative to the content root (or absolute).</summary>
        public string RootPath { get; set; } = "uploads";

        /// <summary>URL path the files are served from.</summary>
        public string RequestPath { get; set; } = "/uploads";

        /// <summary>
        /// Public origin of the API, e.g. https://api.splivo.com. Mobile apps need absolute
        /// URLs, so set this in every environment.
        /// </summary>
        public string? PublicBaseUrl { get; set; }
    }
}
