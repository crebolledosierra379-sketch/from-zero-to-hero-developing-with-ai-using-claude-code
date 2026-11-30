using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Services;

namespace OrderManager.API.ExceptionHandling;

/// <summary>
/// Centralized RFC 7807 translation for every unhandled exception. Only exception types
/// known to carry a caller-safe <see cref="Exception.Message"/> get their message surfaced;
/// everything else becomes a generic 500 so internals (SQL, stack details, etc.) never leak.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const string UnexpectedErrorMessage = "An unexpected error occurred.";

    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    /// <summary>Always returns true — this is the last-resort handler, so an unrecognized
    /// exception type still becomes a generic 500 here rather than falling through
    /// to the framework's default handling.</summary>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, detail) = exception switch
        {
            OrderValidationException => (StatusCodes.Status400BadRequest, exception.Message),
            // Pre-existing paging guard (GetPagedAsync): controller-guarded, service throw is
            // a backstop for non-HTTP callers — same pattern as OrderValidationException.
            ArgumentOutOfRangeException => (StatusCodes.Status400BadRequest, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, UnexpectedErrorMessage)
        };

        _logger.Log(statusCode >= StatusCodes.Status500InternalServerError ? LogLevel.Error : LogLevel.Information,
            exception, "{StatusCode} handling {Method} {Path}",
            statusCode, httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = statusCode;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Detail = detail
            }
        });
    }
}
