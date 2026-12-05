using System.Text.Json;
using ProductInventory.Api.Mcp;
using ProductInventory.Application.Products.Commands;
using ProductInventory.Application.Products.Queries;

namespace ProductInventory.UnitTests.Products;

public sealed class ProductMcpToolsTests
{
    private static ProductMcpTools CreateTools(InMemoryProductRepository repository) =>
        new(
            new GetAllProductsQueryHandler(repository),
            new GetProductByIdQueryHandler(repository),
            new CreateProductCommandHandler(repository),
            new UpdateProductCommandHandler(repository),
            new DeleteProductCommandHandler(repository));

    [Fact]
    public async Task CrudFlow_ThroughMcpTools_WorksEndToEnd()
    {
        var repository = new InMemoryProductRepository();
        var tools = CreateTools(repository);

        var createJson = await tools.CreateProductAsync("SSD 1TB", 25, 89.99m);
        using var createDoc = JsonDocument.Parse(createJson);
        Assert.True(createDoc.RootElement.GetProperty("success").GetBoolean());
        var idProduct = createDoc.RootElement.GetProperty("data").GetProperty("idProduct").GetString()!;

        var getJson = await tools.GetProductAsync(idProduct);
        using var getDoc = JsonDocument.Parse(getJson);
        Assert.True(getDoc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("SSD 1TB", getDoc.RootElement.GetProperty("data").GetProperty("productName").GetString());

        var updateJson = await tools.UpdateProductAsync(idProduct, "NVMe SSD 1TB", 40, 99.99m);
        using var updateDoc = JsonDocument.Parse(updateJson);
        Assert.True(updateDoc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(40, updateDoc.RootElement.GetProperty("data").GetProperty("productAmount").GetInt32());

        var listJson = await tools.ListProductsAsync("NVMe");
        using var listDoc = JsonDocument.Parse(listJson);
        Assert.True(listDoc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(1, listDoc.RootElement.GetProperty("data").GetArrayLength());

        var deleteJson = await tools.DeleteProductAsync(idProduct);
        using var deleteDoc = JsonDocument.Parse(deleteJson);
        Assert.True(deleteDoc.RootElement.GetProperty("success").GetBoolean());
        Assert.True(deleteDoc.RootElement.GetProperty("data").GetBoolean());
    }

    [Fact]
    public async Task GetProductAsync_WithInvalidGuid_ReturnsStructuredValidationError()
    {
        var tools = CreateTools(new InMemoryProductRepository());

        var json = await tools.GetProductAsync("not-a-guid");
        using var doc = JsonDocument.Parse(json);

        Assert.False(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("validation_error", doc.RootElement.GetProperty("errorCode").GetString());
    }

    [Fact]
    public async Task DeleteProductAsync_WithMissingGuid_ReturnsNotFoundError()
    {
        var tools = CreateTools(new InMemoryProductRepository());

        var json = await tools.DeleteProductAsync(Guid.NewGuid().ToString());
        using var doc = JsonDocument.Parse(json);

        Assert.False(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("not_found", doc.RootElement.GetProperty("errorCode").GetString());
    }
}
