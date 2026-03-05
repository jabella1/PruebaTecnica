using Carter;
using MediatR;
using PruebaTW.Application.Features.Productos.V1.DTOs;
using PruebaTW.Application.Features.Productos.V1.Queries;

namespace PruebaTW.Application.Features.Productos.Endpoints;

public class ListarProductosEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (int? page, int? pageSize, string? name, ISender sender) =>
            {
                var query = new ListarProductosQuery(
                    page ?? 1,
                    pageSize ?? 10,
                    name
                );

                var result = await sender.Send(query);
                return Results.Ok(result);
            })
            .WithName("ListProducts")
            .WithTags("Products")
            .Produces<ListarProductosResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);
    }
}