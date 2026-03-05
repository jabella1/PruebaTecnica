using Carter;
using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.Queries;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.Endpoints;

public class ListarOrdenesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/orders", async (ISender sender) =>
            {
                var result = await sender.Send(new ListarOrdenesQuery());
                return Results.Ok(result);
            })
            .WithName("ListOrders")
            .WithTags("Orders")
            .Produces<List<OrderDto>>(StatusCodes.Status200OK);
    }
}