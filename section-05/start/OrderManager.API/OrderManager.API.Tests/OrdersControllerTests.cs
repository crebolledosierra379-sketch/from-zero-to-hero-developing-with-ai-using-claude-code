using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using OrderManager.API.Controllers;
using OrderManager.API.Dtos;
using OrderManager.API.Services;

namespace OrderManager.API.Tests;

public class OrdersControllerTests
{
    // Records whether Create ever reached the service, so we can assert the
    // request is rejected before any work happens.
    private sealed class RecordingOrderService : IOrderService
    {
        public bool CreateCalled { get; private set; }
        public bool GetPagedCalled { get; private set; }
        public int LastPage { get; private set; }
        public int LastPageSize { get; private set; }

        public Task<List<OrderDto>> GetAllAsync() => Task.FromResult(new List<OrderDto>());

        public Task<PagedResult<OrderDto>> GetPagedAsync(int page, int pageSize)
        {
            GetPagedCalled = true;
            LastPage = page;
            LastPageSize = pageSize;
            return Task.FromResult(new PagedResult<OrderDto>(new List<OrderDto>(), page, pageSize, 0));
        }

        public Task<OrderDto?> GetByIdAsync(int id) => Task.FromResult<OrderDto?>(null);

        public Task<List<OrderDto>?> GetByCustomerIdAsync(int customerId) =>
            Task.FromResult<List<OrderDto>?>(null);

        public Task<OrderDto> CreateAsync(CreateOrderDto request)
        {
            CreateCalled = true;
            return Task.FromResult(new OrderDto(1, request.CustomerId, "Acme", DateTime.UtcNow,
                new List<OrderLineDto>(), 0m, null, 0m, 0m));
        }
    }

    private static OrdersController CreateController(IOrderService service)
    {
        // AddControllers() registers the real ProblemDetailsFactory that
        // ControllerBase.Problem() resolves off HttpContext.RequestServices.
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();

        return new OrdersController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    RequestServices = services.BuildServiceProvider()
                }
            }
        };
    }

    [Fact]
    public async Task Create_WithEmptyLines_Returns400ProblemDetails()
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.Create(new CreateOrderDto(1, new List<CreateOrderLineDto>()));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal(OrderValidationException.EmptyLinesMessage, problem.Detail);
        Assert.False(service.CreateCalled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Create_WithNonPositiveQuantity_Returns400ProblemDetails(int quantity)
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.Create(new CreateOrderDto(1, new List<CreateOrderLineDto> { new(1, 1), new(2, quantity) }));

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal(OrderValidationException.NonPositiveQuantityMessage, problem.Detail);
        Assert.False(service.CreateCalled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetAll_WithInvalidPage_Returns400ProblemDetails(int page)
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.GetAll(page);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal(PagingRules.InvalidPageMessage, problem.Detail);
        Assert.False(service.GetPagedCalled);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task GetAll_WithInvalidPageSize_Returns400ProblemDetails(int pageSize)
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.GetAll(pageSize: pageSize);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal(PagingRules.InvalidPageSizeMessage, problem.Detail);
        Assert.False(service.GetPagedCalled);
    }

    [Fact]
    public async Task GetAll_WithNoQueryParameters_RequestsFirstPageOfTwenty()
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var paged = Assert.IsType<PagedResult<OrderDto>>(ok.Value);
        Assert.True(service.GetPagedCalled);
        Assert.Equal(1, service.LastPage);
        Assert.Equal(20, service.LastPageSize);
        Assert.Equal(1, paged.Page);
        Assert.Equal(20, paged.PageSize);
    }

    [Fact]
    public async Task GetAll_WithValidPaging_PassesValuesToServiceAndReturnsOk()
    {
        var service = new RecordingOrderService();
        var controller = CreateController(service);

        var result = await controller.GetAll(page: 3, pageSize: 100);

        Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(3, service.LastPage);
        Assert.Equal(100, service.LastPageSize);
    }
}
