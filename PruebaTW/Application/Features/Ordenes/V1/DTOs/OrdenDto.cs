namespace PruebaTW.Application.Features.Ordenes.V1.DTOs;

public class CreateOrderItemDto
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

public class CreateOrderRequest
{
    public string CustomerName { get; init; } = string.Empty;
    public List<CreateOrderItemDto> Items { get; init; } = new();
}

public class OrderItemDto
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public class OrderDto
{
    public int Id { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public List<OrderItemDto> Items { get; init; } = new();
}

public class CreateOrderResponse
{
    public int Id { get; init; }
}