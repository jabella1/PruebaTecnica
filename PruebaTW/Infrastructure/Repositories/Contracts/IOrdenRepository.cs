using PruebaTW.Domain.Entities;

namespace PruebaTW.Infrastructure.Repositories.Contracts;

public interface IOrdenRepository
{
    Task<List<Order>> GetOrdersWithItemsAsync(CancellationToken ct);
    Task<Order?> GetOrderByIdWithItemsAsync(int id, CancellationToken ct);

    Task<Product?> GetProductByIdAsync(int id, CancellationToken ct);

    Task AddOrderAsync(Order order, CancellationToken ct);

    Task ExecuteTransactionAsync(Func<Task> action, CancellationToken ct);
}