using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Commands;
using ProductInventory.Application.Products.Queries;

namespace ProductInventory.UnitTests.Products;

public sealed class ProductCqrsHandlerTests
{
    [Fact]
    public async Task CreateProductCommand_ValidRequest_PersistsAndReturnsDto()
    {
        var repository = new InMemoryProductRepository();
        var handler = new CreateProductCommandHandler(repository);

        var result = await handler.HandleAsync(new CreateProductCommand("USB-C Hub", 20, 39.90m));

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotEqual(Guid.Empty, result.Value!.IdProduct);
        Assert.Equal("USB-C Hub", result.Value.ProductName);
        Assert.Equal(20, result.Value.ProductAmount);
        Assert.Equal(39.90m, result.Value.ProductPrice);

        var stored = await repository.GetByIdAsync(result.Value.IdProduct);
        Assert.NotNull(stored);
    }

    [Fact]
    public async Task CreateProductCommand_InvalidAmount_ReturnsValidationError()
    {
        var repository = new InMemoryProductRepository();
        var handler = new CreateProductCommandHandler(repository);

        var result = await handler.HandleAsync(new CreateProductCommand("Monitor", -5, 299.00m));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task GetAllProductsQuery_WithSearchFilter_ReturnsMatchingProducts()
    {
        var repository = new InMemoryProductRepository();
        var createHandler = new CreateProductCommandHandler(repository);
        await createHandler.HandleAsync(new CreateProductCommand("Wireless Mouse", 10, 29.99m));
        await createHandler.HandleAsync(new CreateProductCommand("Mechanical Keyboard", 5, 119.99m));
        await createHandler.HandleAsync(new CreateProductCommand("Gaming Mousepad", 30, 19.99m));

        var queryHandler = new GetAllProductsQueryHandler(repository);
        var result = await queryHandler.HandleAsync(new GetAllProductsQuery("mouse"));

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Count);
        Assert.Contains(result.Value, p => p.ProductName == "Wireless Mouse");
        Assert.Contains(result.Value, p => p.ProductName == "Gaming Mousepad");
    }

    [Fact]
    public async Task GetProductByIdQuery_MissingId_ReturnsNotFound()
    {
        var repository = new InMemoryProductRepository();
        var queryHandler = new GetProductByIdQueryHandler(repository);

        var result = await queryHandler.HandleAsync(new GetProductByIdQuery(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task UpdateProductCommand_ExistingProduct_UpdatesValues()
    {
        var repository = new InMemoryProductRepository();
        var createHandler = new CreateProductCommandHandler(repository);
        var created = await createHandler.HandleAsync(new CreateProductCommand("Webcam", 8, 59.99m));

        var updateHandler = new UpdateProductCommandHandler(repository);
        var updated = await updateHandler.HandleAsync(
            new UpdateProductCommand(created.Value!.IdProduct, "4K Webcam", 12, 89.99m));

        Assert.True(updated.IsSuccess);
        Assert.Equal("4K Webcam", updated.Value!.ProductName);
        Assert.Equal(12, updated.Value.ProductAmount);
        Assert.Equal(89.99m, updated.Value.ProductPrice);
    }

    [Fact]
    public async Task DeleteProductCommand_ExistingProduct_RemovesFromRepository()
    {
        var repository = new InMemoryProductRepository();
        var createHandler = new CreateProductCommandHandler(repository);
        var created = await createHandler.HandleAsync(new CreateProductCommand("Desk Lamp", 4, 24.50m));

        var deleteHandler = new DeleteProductCommandHandler(repository);
        var deleted = await deleteHandler.HandleAsync(new DeleteProductCommand(created.Value!.IdProduct));

        Assert.True(deleted.IsSuccess);
        Assert.True(deleted.Value);
        Assert.Null(await repository.GetByIdAsync(created.Value.IdProduct));
    }

    [Fact]
    public async Task DeleteProductCommand_MissingProduct_ReturnsNotFound()
    {
        var repository = new InMemoryProductRepository();
        var deleteHandler = new DeleteProductCommandHandler(repository);

        var result = await deleteHandler.HandleAsync(new DeleteProductCommand(Guid.NewGuid()));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
