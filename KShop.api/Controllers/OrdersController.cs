using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KShop.ApplicationCore.Entities;
using KShop.ApplicationCore.Interfaces;
using KShop.api.Dtos;
using System.Security.Claims;

namespace KShop.api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult> CreateOrder(CreateOrderDto orderDto)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

        var orderItems = orderDto.Items.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            UnitPrice = i.UnitPrice,
            Units = i.Units
        }).ToList();

        await _orderService.CreateOrderAsync(userEmail, orderItems);
        return Ok();
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Order>>> GetOrders()
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

        var orders = await _orderService.GetOrdersByBuyerIdAsync(userEmail);
        return Ok(orders);
    }
}
