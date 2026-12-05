using ProductInventory.Domain.Entities;

namespace ProductInventory.Domain.Interfaces;

/// <summary>
/// Persistence abstraction for <see cref="Product"/> aggregates.
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid idProduct, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid idProduct, CancellationToken cancellationToken = default);
}
