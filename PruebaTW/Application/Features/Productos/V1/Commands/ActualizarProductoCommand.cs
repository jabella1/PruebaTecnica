using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.V1.Commands;

public class ActualizarProductoCommand(int id, string name, decimal price, int stock)
    : IRequest<ActualizarProductoResponse>
{
    public int Id { get; init; } = Guard.Against.NegativeOrZero(id, nameof(id), "El id del producto debe ser un numero positivo.");

    public string Name { get; init; } = Guard.Against.NullOrWhiteSpace(name, nameof(name), "El nombre del producto es obligatorio.");

    public decimal Price { get; init; } = Guard.Against.NegativeOrZero(price, nameof(price), "El precio debe ser mayor que cero.");

    public int Stock { get; init; } = Guard.Against.Negative(stock, nameof(stock), "El stock no puede ser negativo.");
}