namespace PruebaTW.Application.Features.Productos.V1.DTOs;

public sealed class CrearListadoProductosResponse
{
    public int CreatedCount { get; init; }
    public List<int> CreatedIds { get; init; } = new();
}