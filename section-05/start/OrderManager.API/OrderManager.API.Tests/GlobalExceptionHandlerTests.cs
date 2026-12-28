using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

public class GlobalExceptionHandlerTests
{
    private static (GlobalExceptionHandler Handler, DefaultHttpContext Context, MemoryStream Body) Create()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProblemDetails();
        var provider = services.BuildServiceProvider();

        var body = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = body;

        var handler = new GlobalExceptionHandler(
            provider.GetRequiredService<IProblemDetailsService>(),
            NullLogger<GlobalExceptionHandler>.Instance);

        return (handler, context, body);
    }

    private static ProblemDetails ReadProblem(MemoryStream body)
    {
        body.Position = 0;
        return JsonSerializer.Deserialize<ProblemDetails>(
            body, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    [Fact]
    public async Task TryHandleAsync_ValidationException_Returns400WithItsSafeMessage()
    {
        var (handler, context, body) = Create();
        var exception = OrderValidationException.ProductNotFound(42);

        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        var problem = ReadProblem(body);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("Product 42 not found.", problem.Detail);
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_Returns500WithGenericMessageAndNoLeak()
    {
        var (handler, context, body) = Create();
        var exception = new InvalidOperationException("connection string Server=prod;Password=hunter2");

        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        var problem = ReadProblem(body);
        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
        Assert.Equal("An unexpected error occurred.", problem.Detail);

        body.Position = 0;
        var raw = new StreamReader(body).ReadToEnd();
        Assert.DoesNotContain("hunter2", raw);
        Assert.DoesNotContain(nameof(InvalidOperationException), raw);
    }

    [Fact]
    public async Task TryHandleAsync_ClientAbortedRequest_WritesNothing()
    {
        var (handler, context, body) = Create();
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        context.RequestAborted = cts.Token;

        var handled = await handler.TryHandleAsync(
            context, new OperationCanceledException(cts.Token), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(0, body.Length);
    }
}
