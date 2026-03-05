using MediatR;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Domain.Entities;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Productos.V1.Commands.Handlers;

public class CrearListadoOrdenesCommandHandler(IProductoRepository productoRepository)
    : IRequestHandler<CrearListadoProductosCommand, CrearListadoProductosResponse>
{
    public async Task<CrearListadoProductosResponse> Handle(
        CrearListadoProductosCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            throw new ArgumentException("Debe enviar al menos un producto.");
        }

        var products = request.Items.Select(x => new Product
        {
            Name = x.Name,
            Price = x.Price,
            Stock = x.Stock,
            CreatedAt = DateTime.UtcNow
        }).ToList();
        
        await productoRepository.CreateProductsAsync(products, cancellationToken);
        await productoRepository.SaveChangesAsync(cancellationToken);

        return new CrearListadoProductosResponse
        {
            CreatedCount = products.Count,
            CreatedIds = products.Select(x => x.Id).ToList()
        };
    }
}