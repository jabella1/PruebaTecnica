using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.V1.Queries;

public class ListarProductosQuery(int page, int pageSize, string? name)
    : IRequest<ListarProductosResponse>
{
    public int Page { get; init; } =
        Guard.Against.NegativeOrZero(page, nameof(page), "Page debe ser mayor que cero.");

    public int PageSize { get; init; } =
        Guard.Against.OutOfRange(pageSize, nameof(pageSize), 1, 100, "PageSize debe estar entre 1 y 100.");

    public string? Name { get; init; } = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
}