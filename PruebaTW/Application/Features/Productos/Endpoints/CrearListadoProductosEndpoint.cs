using Carter;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.Commands;
using PruebaTW.Application.Features.Productos.V1.DTOs;

namespace PruebaTW.Application.Features.Productos.Endpoints;

public class CrearListadoProductosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/products", async (CrearListadoProductosCommand request, ISender sender) =>
            {
                var response = await sender.Send(request);
                return Results.Created("/api/products", response);
            })
            .WithName("CreateProductsBulk")
            .WithTags("Products")
            .Accepts<CrearListadoProductosCommand>("application/json")
            .Produces<CrearListadoProductosResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);
    }
}