using KShop.ApplicationCore.Entities;
using KShop.ApplicationCore.Interfaces;
using KShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace KShop.Infrastructure.Services;
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task CreateOrderAsync(string buyerId, List<OrderItem> items)
    {
        var order = new Order { BuyerId = buyerId };
        foreach (var item in items)
        {
            order.AddItem(item.ProductId, item.UnitPrice, item.Units);
        }
        await _orderRepository.AddAsync(order);
    }

    public async Task<IReadOnlyList<Order>> GetOrdersByBuyerIdAsync(string buyerId)
    {
        return await _orderRepository.GetByBuyerIdAsync(buyerId);
    }
}
