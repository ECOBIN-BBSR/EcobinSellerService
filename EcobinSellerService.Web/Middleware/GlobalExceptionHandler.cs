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
            return false;
        }

        if (exception is OperationCanceledException &&
            httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var (statusCode, message) = exception switch
        {
            UnauthorizedAccessException =>
                (StatusCodes.Status401Unauthorized,
                 exception.Message),

            ArgumentException =>
                (StatusCodes.Status400BadRequest,
                 exception.Message),

            KeyNotFoundException =>
                (StatusCodes.Status404NotFound,
                 exception.Message),

            InvalidOperationException =>
                (StatusCodes.Status409Conflict,
                 exception.Message),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "An unexpected error occurred.")
        };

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
