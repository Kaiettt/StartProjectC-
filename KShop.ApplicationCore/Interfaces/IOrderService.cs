using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(string buyerId, List<OrderItem> items);
    Task<IReadOnlyList<Order>> GetOrdersByBuyerIdAsync(string buyerId);
}
