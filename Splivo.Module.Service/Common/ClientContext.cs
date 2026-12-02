namespace Splivo.Module.Service.Common
{
    /// <summary>Information about the calling client, recorded with each refresh token (session).</summary>
    public sealed record ClientContext(string? IpAddress, string? DeviceName);
}
