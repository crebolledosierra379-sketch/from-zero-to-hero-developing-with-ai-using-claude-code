using Microsoft.AspNetCore.Mvc;
using OrderManager.API.Dtos;
using OrderManager.API.Services;

namespace OrderManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public CustomersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("{customerId:int}/orders")]
    public async Task<ActionResult<List<OrderDto>>> GetOrders(int customerId)
    {
        var orders = await _orderService.GetByCustomerIdAsync(customerId);
        return orders is null ? NotFound() : Ok(orders);
    }
}
