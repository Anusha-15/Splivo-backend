namespace Splivo.Module.Core
{
    public static class RateLimitPolicies
    {
        /// <summary>Per-IP limit for credential and token endpoints (brute force / abuse protection).</summary>
        public const string Auth = "auth";
    }
}
