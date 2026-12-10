
using EcobinSellerService.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace EcobinSellerService.Web.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            _logger.LogWarning(
                exception,
                "The response has already started. The exception cannot be handled.");

            return false;
        }

        // Handle client-request cancellation separately.
        if (exception is OperationCanceledException &&
            httpContext.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Request was cancelled by the client. {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);

            return false;
        }

        var (statusCode, message) = exception switch
        {
            InvalidCredentialsException =>
                (StatusCodes.Status401Unauthorized,
                    exception.Message),

            InvalidRefreshTokenException =>
                (StatusCodes.Status401Unauthorized,
                    exception.Message),

            NotFoundException =>
                (StatusCodes.Status404NotFound,
                    exception.Message),

            ConflictException =>
                (StatusCodes.Status409Conflict,
                    exception.Message),

            _ =>
                (StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.")
        };

        // Delete the refresh-token cookie if refresh authentication fails.
        if (exception is InvalidRefreshTokenException &&
            httpContext.Request.Path.Equals(
                "/api/auth/refresh",
                StringComparison.OrdinalIgnoreCase))
        {
            httpContext.Response.Cookies.Delete(
                "refreshToken",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/api/auth"
                });
        }

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred. {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status {StatusCode}. {Method} {Path}",
                statusCode,
                httpContext.Request.Method,
                httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new
            {
                StatusCode = statusCode,
                Message = message
            },
            cancellationToken);

        return true;
    }
}
