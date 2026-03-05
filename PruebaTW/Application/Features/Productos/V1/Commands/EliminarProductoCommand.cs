using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.V1.Commands;

public class EliminarProductoCommand(int id) : IRequest<EliminarProductoResponse>
{
    public int Id { get; init; } =
        Guard.Against.NegativeOrZero(id, nameof(id), "Product id must be greater than zero.");
}