using Carter;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.Queries;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.Endpoints;

public class ObtenerProductoPorIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new ObtenerProductoPorIdQuery(id));

                if (result is null)
                    return Results.NotFound(new { error = "Product not found" });

                return Results.Ok(result);
            })
            .WithName("GetProductById")
            .WithTags("Products")
            .Produces<ObtenerProductoPorIdResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }
}