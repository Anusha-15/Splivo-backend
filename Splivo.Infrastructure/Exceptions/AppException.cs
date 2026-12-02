using Microsoft.AspNetCore.Http;

namespace Splivo.Infrastructure.Exceptions
{
    /// <summary>
    /// Base for expected business errors. The message is safe to return to clients;
    /// the global exception handler turns these into ProblemDetails responses.
    /// </summary>
    public abstract class AppException : Exception
    {
        protected AppException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }

        public int StatusCode { get; }
    }

    public sealed class BadRequestException(string message)
        : AppException(message, StatusCodes.Status400BadRequest);

    public sealed class UnauthorizedException(string message)
        : AppException(message, StatusCodes.Status401Unauthorized);

    public sealed class ForbiddenException(string message)
        : AppException(message, StatusCodes.Status403Forbidden);

    public sealed class NotFoundException(string message)
        : AppException(message, StatusCodes.Status404NotFound);

    public sealed class ConflictException(string message)
        : AppException(message, StatusCodes.Status409Conflict);
}
