using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Mappings;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.Application.Products.Queries;

public sealed record GetAllProductsQuery(string? Search = null) : IQuery<Result<IReadOnlyList<ProductDto>>>;

public sealed class GetAllProductsQueryHandler
    : IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductDto>>>
{
    private readonly IProductRepository _repository;

    public GetAllProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IReadOnlyList<ProductDto>>> HandleAsync(
        GetAllProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(query.Search, cancellationToken);
        return Result<IReadOnlyList<ProductDto>>.Success(products.ToDtos());
    }
}
