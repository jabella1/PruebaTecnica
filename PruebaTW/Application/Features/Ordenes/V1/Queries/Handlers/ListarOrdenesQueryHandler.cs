using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;
using PruebaTW.Application.Features.Ordenes.V1.Queries;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Ordenes.V1.Queries.Handlers;

public class ListarOrdenesQueryHandler(IOrdenRepository repository)
    : IRequestHandler<ListarOrdenesQuery, List<OrderDto>>
{
    public async Task<List<OrderDto>> Handle(ListarOrdenesQuery request, CancellationToken ct)
    {
        var orders = await repository.GetOrdersWithItemsAsync(ct);

        return orders.Select(o => new OrderDto
        {
            Id = o.Id,
            CustomerName = o.CustomerName,
            CreatedAt = o.CreatedAt,
            Items = o.OrderItems.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        }).ToList();
    }
}