using MediatR;
using PruebaTW.Application.Features.Productos.V1.Queries;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Productos.V1.Queries.Handlers;

public class ObtenerProductoPorIdQueryHandler(IProductoRepository repository)
    : IRequestHandler<ObtenerProductoPorIdQuery, ObtenerProductoPorIdResponse?>
{
    public async Task<ObtenerProductoPorIdResponse?> Handle(
        ObtenerProductoPorIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetProductByIdAsync(request.Id, cancellationToken);

        if (product is null)
            return null;

        return new ObtenerProductoPorIdResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            CreatedAt = product.CreatedAt
        };
    }
}