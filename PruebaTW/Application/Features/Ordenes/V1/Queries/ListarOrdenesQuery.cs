using MediatR;
using PruebaTW.Application.Features.Ordenes.V1.DTOs;

namespace PruebaTW.Application.Features.Ordenes.V1.Queries;

public class ListarOrdenesQuery : IRequest<List<OrderDto>>
{
}