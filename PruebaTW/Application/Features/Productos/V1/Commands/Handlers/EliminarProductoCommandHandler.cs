using MediatR;
using Microsoft.EntityFrameworkCore;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Domain.Validations;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Productos.V1.Commands.Handlers;

public class EliminarProductoCommandHandler(IProductoRepository repository)
    : IRequestHandler<EliminarProductoCommand, EliminarProductoResponse>
{
    public async Task<EliminarProductoResponse> Handle(EliminarProductoCommand request, CancellationToken ct)
    {
        var product = await repository.GetProductByIdAsync(request.Id, ct);

        if (product is null)
            return new EliminarProductoResponse { Status = EliminarProductoStatus.NotFound };

        var referenced = await repository.IsProductReferencedAsync(request.Id, ct);
        if (referenced)
            throw new ConflictException("No se puede eliminar el producto porque esta referenciado en pedidos.");

        repository.RemoveProduct(product);

        try
        {
            await repository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return new EliminarProductoResponse { Status = EliminarProductoStatus.Referenced };
        }

        return new EliminarProductoResponse { Status = EliminarProductoStatus.Deleted };
    }
}