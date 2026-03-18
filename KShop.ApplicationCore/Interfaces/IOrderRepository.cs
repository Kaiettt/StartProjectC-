using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Interfaces;

public interface IOrderRepository : IAsyncRepository<Order>
{
    Task<Order?> GetByIdWithItemsAsync(int id);
    Task<IReadOnlyList<Order>> GetByBuyerIdAsync(string buyerId);
}
