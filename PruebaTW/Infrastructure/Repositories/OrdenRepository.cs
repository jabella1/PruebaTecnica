using Microsoft.EntityFrameworkCore;
using PruebaTW.Domain.Entities;
using PruebaTW.Infrastructure.Persistence;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Infrastructure.Repositories;

public class OrdenRepository(PruebaTwContext dbContext) : IOrdenRepository
{
    public async Task<List<Order>> GetOrdersWithItemsAsync(CancellationToken ct)
    {
        return await dbContext.Orders
            .Include(o => o.OrderItems)
            .ToListAsync(ct);
    }

    public async Task<Order?> GetOrderByIdWithItemsAsync(int id, CancellationToken ct)
    {
        return await dbContext.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public async Task<Product?> GetProductByIdAsync(int id, CancellationToken ct)
    {
        return await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task AddOrderAsync(Order order, CancellationToken ct)
    {
        await dbContext.Orders.AddAsync(order, ct);
    }

    public async Task<bool> IsProductReferencedAsync(int productId, CancellationToken ct)
    {
        return await dbContext.OrderItems.AnyAsync(x => x.ProductId == productId, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await dbContext.SaveChangesAsync(ct);
    }

    //TODO: se podria mejorar con el patron UNit of work
    public async Task ExecuteTransactionAsync(Func<Task> action, CancellationToken ct)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await dbContext.Database.BeginTransactionAsync(ct);

            await action();

            await dbContext.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
        });
    }
}