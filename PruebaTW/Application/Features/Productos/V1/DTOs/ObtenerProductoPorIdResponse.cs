namespace PruebaTW.Application.Features.Productos.V1.DTOs;

public class ObtenerProductoPorIdResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
    public DateTime CreatedAt { get; init; }
}