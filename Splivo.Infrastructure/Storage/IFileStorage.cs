namespace Splivo.Infrastructure.Storage
{
    public interface IFileStorage
    {
        /// <summary>Saves the content under a new random name and returns its storage key.</summary>
        Task<string> SaveAsync(Stream content, string folder, string extension,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>Absolute URL for a key (root-relative if no public base URL is configured).</summary>
        string GetPublicUrl(string key);
    }
}
