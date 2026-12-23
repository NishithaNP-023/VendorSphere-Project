using Microsoft.AspNetCore.Diagnostics;

namespace VendorSphere.Api.Exceptions;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, message) = exception is AppException app
            ? (app.StatusCode, app.Message)
            : (StatusCodes.Status500InternalServerError, "An unexpected error occurred.");

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { message }, ct);
        return true;
    }
}