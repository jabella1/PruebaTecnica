using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.Commands;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;
using PruebaTW.Domain.Entities;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Application.Features.Ordenes.V1.Commands.Handlers;

public class CrearOrdenCommandHandler(IOrdenRepository repository)
    : IRequestHandler<CrearOrdenCommand, CreateOrderResponse>
{
    public async Task<CreateOrderResponse> Handle(CrearOrdenCommand request, CancellationToken ct)
    {
        if (request.Items.Count == 0)
            throw new ArgumentException("La orden debe tener al menos un item.");

        var order = new Order
        {
            CustomerName = request.CustomerName.Trim(),
            CreatedAt = DateTime.UtcNow,
            OrderItems = new List<OrderItem>()
        };

        await repository.ExecuteTransactionAsync(async () =>
        {
            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                    throw new ArgumentException("La cantidad debe ser mayor que cero.");

                var product = await repository.GetProductByIdAsync(item.ProductId, ct);

                if (product is null)
                    throw new ArgumentException($"El producto con id {item.ProductId} no existe.");

                if (product.Stock - item.Quantity < 0)
                    throw new ArgumentException($"No hay stock suficiente para el producto {item.ProductId}.");

                product.Stock -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            await repository.AddOrderAsync(order, ct);

        }, ct);

        return new CreateOrderResponse { Id = order.Id };
    }
}