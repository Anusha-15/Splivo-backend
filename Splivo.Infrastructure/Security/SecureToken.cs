using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Splivo.Infrastructure.Security
{
    /// <summary>
    /// Opaque random tokens (refresh, password reset, email verification).
    /// Only the SHA-256 hash is ever stored, so a database leak does not expose usable tokens.
    /// </summary>
    public static class SecureToken
    {
        public static string Generate(int byteLength = 32) =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(byteLength));

        public static string Hash(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
