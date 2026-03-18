namespace KShop.api.Dtos;

public record LoginDto(string Email, string Password);
public record RegisterDto(string Email, string Password);
public record OrderItemDto(int ProductId, decimal UnitPrice, int Units);
public record CreateOrderDto(List<OrderItemDto> Items);
