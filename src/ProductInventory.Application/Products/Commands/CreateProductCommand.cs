using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Mappings;
using ProductInventory.Domain.Entities;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.Application.Products.Commands;

public sealed record CreateProductCommand(
    string ProductName,
    int ProductAmount,
    decimal ProductPrice) : ICommand<Result<ProductDto>>;

public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _repository;

    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ProductDto>> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var validationError = Product.Validate(
            command.ProductName,
            command.ProductAmount,
            command.ProductPrice);

        if (validationError is not null)
        {
            return Result<ProductDto>.ValidationError(validationError);
        }

        var product = Product.Create(
            command.ProductName,
            command.ProductAmount,
            command.ProductPrice);

        await _repository.AddAsync(product, cancellationToken);
        return Result<ProductDto>.Success(product.ToDto());
    }
}
