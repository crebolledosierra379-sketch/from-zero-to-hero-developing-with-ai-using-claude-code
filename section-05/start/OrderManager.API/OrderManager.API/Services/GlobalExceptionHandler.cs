using Microsoft.AspNetCore.Diagnostics;

namespace OrderManager.API.Services;

/// <summary>
/// Single place that turns exceptions into RFC 7807 responses. Only
/// <see cref="OrderValidationException"/> messages reach the client; anything else is
/// logged and answered with a generic 500.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public const string UnexpectedErrorMessage = "An unexpected error occurred.";

    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetails,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // The client went away; there is nobody to write a response to.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            return true;
        }

        int status;
        string detail;

        if (exception is OrderValidationException)
        {
            status = StatusCodes.Status400BadRequest;
            detail = exception.Message;
            _logger.LogInformation("Order request rejected: {Message}", exception.Message);
        }
        else
        {
            status = StatusCodes.Status500InternalServerError;
            detail = UnexpectedErrorMessage;
            _logger.LogError(exception, "Unhandled exception for {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = status;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Status = status, Detail = detail }
        });
    }
}
