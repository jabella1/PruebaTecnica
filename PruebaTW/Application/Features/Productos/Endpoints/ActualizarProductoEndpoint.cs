using Carter;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.Endpoints;

public class ActualizarProductoEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/products/{id:int}", async (int id, ActualizarProductoCommand request, ISender sender) =>
            {
                if (id != request.Id)
                    return Results.BadRequest(new { error = "El id de la ruta no coincide con el id del body." });

                var result = await sender.Send(request);
                return Results.Ok(result);
            })
            .WithName("UpdateProduct")
            .WithTags("Products")
            .Accepts<ActualizarProductoCommand>("application/json")
            .Produces<ActualizarProductoResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);
    }
}