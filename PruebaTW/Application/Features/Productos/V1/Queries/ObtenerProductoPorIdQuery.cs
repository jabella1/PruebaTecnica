using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.V1.Queries;

public class ObtenerProductoPorIdQuery(int id) : IRequest<ObtenerProductoPorIdResponse?>
{
    public int Id { get; init; } =
        Guard.Against.NegativeOrZero(id, nameof(id), "El id del producto debe ser mayor que cero.");
}