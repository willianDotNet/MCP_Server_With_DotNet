using ProductInventory.Domain.Entities;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.UnitTests.Products;

internal sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<Guid, Product> _store = new();

    public Task<IReadOnlyList<Product>> GetAllAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        IEnumerable<Product> query = _store.Values;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyList<Product> results = query
            .OrderBy(p => p.ProductName, StringComparer.Ordinal)
            .ToArray();

        return Task.FromResult(results);
    }

    public Task<Product?> GetByIdAsync(Guid idProduct, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(idProduct, out var product);
        return Task.FromResult(product);
    }

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        _store[product.IdProduct] = product;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _store[product.IdProduct] = product;
        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(Guid idProduct, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_store.Remove(idProduct));
    }
}
