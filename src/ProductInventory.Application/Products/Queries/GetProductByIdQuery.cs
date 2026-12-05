using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Mappings;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.Application.Products.Queries;

public sealed record GetProductByIdQuery(Guid IdProduct) : IQuery<Result<ProductDto>>;

public sealed class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IProductRepository _repository;

    public GetProductByIdQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ProductDto>> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.IdProduct == Guid.Empty)
        {
            return Result<ProductDto>.ValidationError("IdProduct cannot be an empty GUID.");
        }

        var product = await _repository.GetByIdAsync(query.IdProduct, cancellationToken);
        if (product is null)
        {
            return Result<ProductDto>.NotFound($"Product with IdProduct '{query.IdProduct}' was not found.");
        }

        return Result<ProductDto>.Success(product.ToDto());
    }
}
