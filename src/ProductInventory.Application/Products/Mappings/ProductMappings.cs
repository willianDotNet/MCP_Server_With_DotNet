using ProductInventory.Application.Products.Dtos;
using ProductInventory.Domain.Entities;

namespace ProductInventory.Application.Products.Mappings;

/// <summary>
/// Explicit static mapping helpers for <see cref="Product"/> entities (without AutoMapper).
/// </summary>
public static class ProductMappings
{
    public static ProductDto ToDto(this Product product) =>
        new(
            product.IdProduct,
            product.ProductName,
            product.ProductAmount,
            product.ProductPrice);

    public static IReadOnlyList<ProductDto> ToDtos(this IEnumerable<Product> products) =>
        products.Select(static p => p.ToDto()).ToArray();
}
