using Carter;
using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.Commands;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.Endpoints;

public class CrearOrdenEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders", async (CreateOrderRequest body, ISender sender) =>
            {
                var cmd = new CrearOrdenCommand(body.CustomerName, body.Items);
                var result = await sender.Send(cmd);
                return Results.Created($"/api/orders/{result.Id}", result);
            })
            .WithName("CreateOrder")
            .WithTags("Orders")
            .Accepts<CreateOrderRequest>("application/json")
            .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);
    }
}