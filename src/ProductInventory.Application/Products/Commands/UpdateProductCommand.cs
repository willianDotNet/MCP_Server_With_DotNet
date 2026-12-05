using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Mappings;
using ProductInventory.Domain.Entities;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.Application.Products.Commands;

public sealed record UpdateProductCommand(
    Guid IdProduct,
    string ProductName,
    int ProductAmount,
    decimal ProductPrice) : ICommand<Result<ProductDto>>;

public sealed class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, Result<ProductDto>>
{
    private readonly IProductRepository _repository;

    public UpdateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ProductDto>> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.IdProduct == Guid.Empty)
        {
            return Result<ProductDto>.ValidationError("IdProduct cannot be an empty GUID.");
        }

        var validationError = Product.Validate(
            command.ProductName,
            command.ProductAmount,
            command.ProductPrice);

        if (validationError is not null)
        {
            return Result<ProductDto>.ValidationError(validationError);
        }

        var product = await _repository.GetByIdAsync(command.IdProduct, cancellationToken);
        if (product is null)
        {
            return Result<ProductDto>.NotFound($"Product with IdProduct '{command.IdProduct}' was not found.");
        }

        product.Update(command.ProductName, command.ProductAmount, command.ProductPrice);
        await _repository.UpdateAsync(product, cancellationToken);

        return Result<ProductDto>.Success(product.ToDto());
    }
}
