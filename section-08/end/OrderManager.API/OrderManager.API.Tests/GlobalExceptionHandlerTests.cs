using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.ExceptionHandling;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

public class GlobalExceptionHandlerTests
{
    // Hand-written double recording what was handed to IProblemDetailsService, instead of a
    // mocking package — same pattern as RecordingOrderService/StubOrderService elsewhere.
    private sealed class RecordingProblemDetailsService : IProblemDetailsService
    {
        public ProblemDetails? Written { get; private set; }

        public ValueTask<bool> TryWriteAsync(ProblemDetailsContext context)
        {
            Written = context.ProblemDetails;
            return new ValueTask<bool>(true);
        }

        public ValueTask WriteAsync(ProblemDetailsContext context)
        {
            Written = context.ProblemDetails;
            return ValueTask.CompletedTask;
        }
    }

    private static (GlobalExceptionHandler Handler, RecordingProblemDetailsService ProblemDetails, DefaultHttpContext HttpContext) CreateHandler()
    {
        var problemDetails = new RecordingProblemDetailsService();
        var handler = new GlobalExceptionHandler(problemDetails, NullLogger<GlobalExceptionHandler>.Instance);
        return (handler, problemDetails, new DefaultHttpContext());
    }

    [Fact]
    public async Task TryHandleAsync_OrderValidationException_Returns400WithSafeMessage()
    {
        var (handler, problemDetails, httpContext) = CreateHandler();
        var exception = new OrderValidationException("Customer 999 not found.");

        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
        Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Written?.Status);
        Assert.Equal("Customer 999 not found.", problemDetails.Written?.Detail);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_Returns500WithGenericMessage()
    {
        var (handler, problemDetails, httpContext) = CreateHandler();
        var exception = new InvalidOperationException("Failed to reload created order.");

        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        Assert.Equal(StatusCodes.Status500InternalServerError, problemDetails.Written?.Status);
        Assert.Equal("An unexpected error occurred.", problemDetails.Written?.Detail);
    }
}
