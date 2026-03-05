using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.V1.Queries;

public class ObtenerOrdenPorIdQuery(int id) : IRequest<OrderDto?>
{
    public int Id { get; init; } = Guard.Against.NegativeOrZero(id, nameof(id), "Id must be greater than zero.");
}