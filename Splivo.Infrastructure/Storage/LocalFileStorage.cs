using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;

namespace Splivo.Infrastructure.Storage
{
    /// <summary>
    /// Stores files on local disk. Replace with a blob/S3 implementation of
    /// <see cref="IFileStorage"/> when running more than one API instance.
    /// </summary>
    public sealed partial class LocalFileStorage : IFileStorage
    {
        private readonly StorageOptions _options;

        public LocalFileStorage(IOptions<StorageOptions> options, IWebHostEnvironment environment)
        {
            _options = options.Value;
            RootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, _options.RootPath));
            Directory.CreateDirectory(RootPath);
        }

        public string RootPath { get; }

        public string RequestPath => _options.RequestPath;

        public async Task<string> SaveAsync(Stream content, string folder, string extension,
            CancellationToken cancellationToken = default)
        {
            if (!SafeFolder().IsMatch(folder))
                throw new ArgumentException("Invalid folder name.", nameof(folder));
            if (!SafeExtension().IsMatch(extension))
                throw new ArgumentException("Invalid file extension.", nameof(extension));

            var directory = Path.Combine(RootPath, folder);
            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            await using (var file = new FileStream(Path.Combine(directory, fileName),
                             FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await content.CopyToAsync(file, cancellationToken);
            }

            return $"{folder}/{fileName}";
        }

        public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
        {
            var fullPath = Path.GetFullPath(Path.Combine(RootPath, key));

            // Never touch anything outside the storage root (path traversal guard).
            if (fullPath.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                && File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }

        public string GetPublicUrl(string key) =>
            $"{_options.PublicBaseUrl?.TrimEnd('/')}{_options.RequestPath.TrimEnd('/')}/{key}";

        [GeneratedRegex("^[a-z0-9-]{1,50}$")]
        private static partial Regex SafeFolder();

        [GeneratedRegex(@"^\.[a-zA-Z0-9]{1,10}$")]
        private static partial Regex SafeExtension();
    }
}
