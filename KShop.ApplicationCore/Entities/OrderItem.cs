using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Entities;

public class OrderItem : BaseEntity
{
    public int ProductId { get; set; }
    public Product? ItemOrdered { get; set; }
    public decimal UnitPrice { get; set; }
    public int Units { get; set; }
}
