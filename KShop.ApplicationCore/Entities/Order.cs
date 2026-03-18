using KShop.ApplicationCore.Entities;

namespace KShop.ApplicationCore.Entities;

public class Order : BaseEntity
{
    public string BuyerId { get; set; } = string.Empty;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    
    private readonly List<OrderItem> _orderItems = new();
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public decimal Total()
    {
        return _orderItems.Sum(x => x.UnitPrice * x.Units);
    }

    public void AddItem(int productId, decimal unitPrice, int units = 1)
    {
        var existingItem = _orderItems.FirstOrDefault(x => x.ProductId == productId);
        if (existingItem != null)
        {
            existingItem.Units += units;
        }
        else
        {
            _orderItems.Add(new OrderItem
            {
                ProductId = productId,
                UnitPrice = unitPrice,
                Units = units
            });
        }
    }
}
