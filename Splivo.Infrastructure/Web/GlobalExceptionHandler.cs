using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Splivo.Infrastructure.Exceptions;

namespace Splivo.Infrastructure.Web
{
    /// <summary>
    /// Converts exceptions into RFC 7807 ProblemDetails. Business errors keep their message;
    /// anything unexpected is logged and returned as a generic 500 so internals never leak.
    /// </summary>
    public sealed class GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int status;
            string? detail;

            switch (exception)
            {
                case AppException appException:
                    status = appException.StatusCode;
                    detail = appException.Message;
                    break;
                case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                    status = StatusCodes.Status499ClientClosedRequest;
                    detail = null;
                    break;
                default:
                    logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                        httpContext.Request.Method, httpContext.Request.Path);
                    status = StatusCodes.Status500InternalServerError;
                    detail = "An unexpected error occurred.";
                    break;
            }

            httpContext.Response.StatusCode = status;
            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = ReasonPhrases.GetReasonPhrase(status),
                    Detail = detail
                }
            });
        }
    }
}
