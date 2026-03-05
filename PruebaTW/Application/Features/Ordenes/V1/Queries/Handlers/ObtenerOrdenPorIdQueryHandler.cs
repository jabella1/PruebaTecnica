using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;
using PruebaTW.Application.Features.Ordenes.V1.Queries;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Ordenes.V1.Queries.Handlers;

public class ObtenerOrdenPorIdQueryHandler(IOrdenRepository repository)
    : IRequestHandler<ObtenerOrdenPorIdQuery, OrderDto?>
{
    public async Task<OrderDto?> Handle(ObtenerOrdenPorIdQuery request, CancellationToken ct)
    {
        var order = await repository.GetOrderByIdWithItemsAsync(request.Id, ct);
        if (order is null) return null;

        return new OrderDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
}