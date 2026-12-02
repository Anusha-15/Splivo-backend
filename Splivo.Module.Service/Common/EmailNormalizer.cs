namespace Splivo.Module.Service.Common
{
    public static class EmailNormalizer
    {
        /// <summary>Emails are stored trimmed and lower-cased so lookups can use the unique index.</summary>
        public static string Normalize(string email) => email.Trim().ToLowerInvariant();
    }
}
