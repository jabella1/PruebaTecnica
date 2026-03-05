using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.V1.Commands;

public class CrearListadoProductosCommand : IRequest<CrearListadoProductosResponse>
{
    public List<CreateProductItemDto> Items { get; init; } = new();
}

public sealed class CreateProductItemDto
{
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; init; }
}