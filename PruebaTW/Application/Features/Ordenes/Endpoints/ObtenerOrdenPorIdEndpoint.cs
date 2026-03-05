using Carter;
using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.Queries;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.Endpoints;

public class ObtenerOrdenPorIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders/{id:int}", async (int id, ISender sender) =>
            {
                var result = await sender.Send(new ObtenerOrdenPorIdQuery(id));

                if (result is null)
                    return Results.NotFound(new { error = "Order not found" });

                return Results.Ok(result);
            })
            .WithName("GetOrderById")
            .WithTags("Orders")
            .Produces<OrderDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);
    }
}