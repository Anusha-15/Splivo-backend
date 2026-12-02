namespace Splivo.Infrastructure.Security
{
    public interface IPasswordHasher
    {
        string Hash(string password);

        bool Verify(string password, string passwordHash);

        /// <summary>
        /// Runs a verification against a dummy hash so "unknown user" takes as long as
        /// "wrong password", which prevents account enumeration by timing.
        /// </summary>
        void SimulateVerify(string password);
    }
}
