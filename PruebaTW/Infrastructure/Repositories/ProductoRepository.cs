using Microsoft.EntityFrameworkCore;
using PruebaTW.Domain.Entities;
using PruebaTW.Infrastructure.Persistence;
using PruebaTW.Infrastructure.Repositories.Contracts;

namespace PruebaTW.Infrastructure.Repositories;

public class ProductoRepository(PruebaTwContext dbContext) : IProductoRepository
{
    public async Task<List<Product>> CreateProductsAsync(List<Product> products, CancellationToken ct)
    {
        await dbContext.Products.AddRangeAsync(products, ct);
        return products;
    }

    public async Task<bool> ProductExistsAsync(int productId, CancellationToken ct)
    {
        return await dbContext.Products.AnyAsync(x => x.Id == productId, ct);
    }

    public async Task<Product?> GetProductByIdAsync(int id, CancellationToken ct)
    {
        var query = dbContext.Products.AsQueryable();
        return await query.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<(List<Product> Items, int Total)> GetProductsAsync(int page, int pageSize, string? name, CancellationToken ct)
    {
        var query = dbContext.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.Contains(name));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<bool> IsProductReferencedAsync(int productId, CancellationToken ct)
    {
        return await dbContext.OrderItems.AnyAsync(x => x.ProductId == productId, ct);
    }

    public void RemoveProduct(Product product)
    {
        dbContext.Products.Remove(product);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await dbContext.SaveChangesAsync(ct);
    }
}