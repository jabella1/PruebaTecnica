using Ardalis.GuardClauses;
using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.V1.Commands;

public class CrearOrdenCommand(string customerName, List<CreateOrderItemDto> items) : IRequest<CreateOrderResponse>
{
    public string CustomerName { get; init; } =
        Guard.Against.NullOrWhiteSpace(customerName, nameof(customerName), "CustomerName is requeriddo");

    public List<CreateOrderItemDto> Items { get; init; } =
        Guard.Against.Null(items, nameof(items), "Items is requirido");
}