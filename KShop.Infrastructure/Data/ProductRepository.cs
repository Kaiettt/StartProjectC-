using KShop.ApplicationCore.Entities;
using KShop.ApplicationCore.Interfaces;
using KShop.Infrastructure.Data;

namespace KShop.Infrastructure.Data;

public class ProductRepository : EfRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
