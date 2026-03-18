using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
