using Microsoft.EntityFrameworkCore;
using KShop.ApplicationCore.Entities;
using KShop.ApplicationCore.Interfaces;
using KShop.Infrastructure.Data;
namespace KShop.Infrastructure.Data;
public class OrderRepository : EfRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
    
    public async Task<Order?> GetByIdWithItemsAsync(int id)
    {
        return await _dbContext.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<IReadOnlyList<Order>> GetByBuyerIdAsync(string buyerId)
    {
        return await _dbContext.Orders
            .Include(o => o.OrderItems)
            .Where(x => x.BuyerId == buyerId)
            .ToListAsync();
    }
}
