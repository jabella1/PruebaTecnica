using PruebaTW.Domain.Entities;

namespace PruebaTW.Infrastructure.Repositories.Contracts;

public interface IProductoRepository
{
    Task<List<Product>> CreateProductsAsync(List<Product> products, CancellationToken ct);

    Task<bool> ProductExistsAsync(int productId, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);

    Task<Product?> GetProductByIdAsync(int id, CancellationToken ct);

    Task<(List<Product> Items, int Total)> GetProductsAsync(int page, int pageSize, string? name, CancellationToken ct);

    Task<bool> IsProductReferencedAsync(int productId, CancellationToken ct);

    void RemoveProduct(Product product);
}