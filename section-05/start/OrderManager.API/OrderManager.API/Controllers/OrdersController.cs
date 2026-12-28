using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Dtos;
using OrderManager.API.Services;

namespace OrderManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetAll(
        [FromQuery] int page = PagingRules.DefaultPage,
        [FromQuery] int pageSize = PagingRules.DefaultPageSize)
    {
        if (page < PagingRules.DefaultPage)
        {
            return Problem(
                detail: PagingRules.InvalidPageMessage,
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (pageSize < PagingRules.MinPageSize || pageSize > PagingRules.MaxPageSize)
        {
            return Problem(
                detail: PagingRules.InvalidPageSizeMessage,
                statusCode: StatusCodes.Status400BadRequest);
        }

        var orders = await _orderService.GetPagedAsync(page, pageSize);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto request)
    {
        if (request.Lines is null || request.Lines.Count == 0)
        {
            return Problem(
                detail: OrderValidationException.EmptyLinesMessage,
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (request.Lines.Any(l => l.Quantity <= 0))
        {
            return Problem(
                detail: OrderValidationException.NonPositiveQuantityMessage,
                statusCode: StatusCodes.Status400BadRequest);
        }

        // OrderValidationException and unexpected failures are translated by GlobalExceptionHandler.
        var created = await _orderService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
