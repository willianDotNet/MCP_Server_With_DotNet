using ProductInventory.Application.Common;
using ProductInventory.Domain.Interfaces;

namespace ProductInventory.Application.Products.Commands;

public sealed record DeleteProductCommand(Guid IdProduct) : ICommand<Result<bool>>;

public sealed class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, Result<bool>>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<bool>> HandleAsync(
        DeleteProductCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.IdProduct == Guid.Empty)
        {
            return Result<bool>.ValidationError("IdProduct cannot be an empty GUID.");
        }

        var deleted = await _repository.DeleteAsync(command.IdProduct, cancellationToken);
        if (!deleted)
        {
            return Result<bool>.NotFound($"Product with IdProduct '{command.IdProduct}' was not found.");
        }

        return Result<bool>.Success(true);
    }
}
