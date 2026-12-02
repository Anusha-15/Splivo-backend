using System.Security.Claims;
using Splivo.Infrastructure.Exceptions;

namespace Splivo.Infrastructure.Security
{
    public static class ClaimsPrincipalExtensions
    {
        public static long GetUserId(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue(AuthClaimTypes.UserId);
            return long.TryParse(value, out var id)
                ? id
                : throw new UnauthorizedException("Invalid access token.");
        }
    }
}
