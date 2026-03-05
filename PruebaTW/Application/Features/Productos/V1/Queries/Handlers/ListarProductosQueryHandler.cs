using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Application.Features.Productos.V1.Queries;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Productos.V1.Queries.Handlers;

public class ListarProductosQueryHandler(IProductoRepository repository)
    : IRequestHandler<ListarProductosQuery, ListarProductosResponse>
{
    public async Task<ListarProductosResponse> Handle(ListarProductosQuery request, CancellationToken ct)
    {
        var (items, total) = await repository.GetProductsAsync(request.Page, request.PageSize, request.Name, ct);

        return new ListarProductosResponse
        {
            Page = request.Page,
            PageSize = request.PageSize,
            Total = total,
            Items = items.Select(p => new ProductoListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                CreatedAt = p.CreatedAt
            }).ToList()
        };
    }
}