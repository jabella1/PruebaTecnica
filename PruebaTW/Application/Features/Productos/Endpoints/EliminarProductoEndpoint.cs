using Carter;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.Endpoints;

public class EliminarProductoEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/products/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new EliminarProductoCommand(id));

                return result.Status switch
                {
                    EliminarProductoStatus.NotFound =>
                        Results.NotFound(new { error = "Producto no encontrado" }),

                    EliminarProductoStatus.Referenced =>
                        Results.Conflict(new { error = "El producto esta referenciado en pedidos y no puede eliminarse" }),

                    EliminarProductoStatus.Deleted =>
                        Results.NoContent(),

                    _ => Results.Problem("Resultado inesperado al eliminar el producto")
                };
            })
            .WithName("DeleteProduct")
            .WithTags("Products")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);
    }
}