namespace PruebaTW.Application.Features.Productos.V1.DTOs;

public class ProductoListItemDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class ListarProductosResponse
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int Total { get; init; }
    public List<ProductoListItemDto> Items { get; init; } = new();
}