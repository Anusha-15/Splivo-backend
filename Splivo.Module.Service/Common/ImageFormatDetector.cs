namespace Splivo.Module.Service.Common
{
    /// <summary>
    /// Identifies an image by its file signature ("magic bytes"). The client-supplied file name
    /// and Content-Type are never trusted.
    /// </summary>
    public static class ImageFormatDetector
    {
        public const int HeaderLength = 12;

        private static ReadOnlySpan<byte> Png => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

        /// <returns>The file extension to store the image with, or null if unsupported.</returns>
        public static string? DetectExtension(ReadOnlySpan<byte> header)
        {
            if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
                return ".jpg";

            if (header.Length >= 8 && header[..8].SequenceEqual(Png))
                return ".png";

            if (header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) && header.Slice(8, 4).SequenceEqual("WEBP"u8))
                return ".webp";

            return null;
        }
    }
}
