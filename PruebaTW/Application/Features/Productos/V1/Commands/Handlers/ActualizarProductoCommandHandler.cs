using MediatR;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Productos.V1.Commands.Handlers;

public class ActualizarProductoCommandHandler(IProductoRepository repository)
    : IRequestHandler<ActualizarProductoCommand, ActualizarProductoResponse>
{
    public async Task<ActualizarProductoResponse> Handle(ActualizarProductoCommand request, CancellationToken cancellationToken)
    {
        var product = await repository.GetProductByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new KeyNotFoundException("Producto no encontrado.");

        product.Name = request.Name;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await repository.SaveChangesAsync(cancellationToken);

        return new ActualizarProductoResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            CreatedAt = product.CreatedAt
        };
    }
}