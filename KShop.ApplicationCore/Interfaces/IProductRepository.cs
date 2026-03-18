using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Interfaces;

public interface IProductRepository : IAsyncRepository<Product>
{
    // Specific product methods can be added here
}
