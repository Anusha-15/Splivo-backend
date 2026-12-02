using Microsoft.AspNetCore.Http;
using Splivo.Module.Service.Common;

namespace Splivo.Module.Core.Extensions
{
    public static class HttpContextExtensions
    {
        public static ClientContext GetClientContext(this HttpContext httpContext, string? deviceName) =>
            new(httpContext.Connection.RemoteIpAddress?.ToString(),
                string.IsNullOrWhiteSpace(deviceName) ? null : deviceName.Trim());
    }
}
