using BCrypt.Net;

namespace Splivo.Infrastructure.Security
{
    /// <summary>BCrypt hasher. Work factor 11 matches the hash already used in seed data.</summary>
    public sealed class BCryptPasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 11;

        private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword(
            "dummy-password-for-timing", WorkFactor);

        public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

        public bool Verify(string password, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch (SaltParseException)
            {
                // Stored value is not a valid BCrypt hash; treat as a failed match.
                return false;
            }
        }

        public void SimulateVerify(string password) => BCrypt.Net.BCrypt.Verify(password, DummyHash);
    }
}
