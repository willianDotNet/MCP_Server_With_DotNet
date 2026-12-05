using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Commands;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Queries;

namespace ProductInventory.Api.Mcp;

/// <summary>
/// MCP tools exposing product inventory CRUD operations for AI agents via CQRS handlers.
/// </summary>
[McpServerToolType]
public sealed class ProductMcpTools
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductDto>>> _getAllHandler;
    private readonly IQueryHandler<GetProductByIdQuery, Result<ProductDto>> _getByIdHandler;
    private readonly ICommandHandler<CreateProductCommand, Result<ProductDto>> _createHandler;
    private readonly ICommandHandler<UpdateProductCommand, Result<ProductDto>> _updateHandler;
    private readonly ICommandHandler<DeleteProductCommand, Result<bool>> _deleteHandler;

    public ProductMcpTools(
        IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductDto>>> getAllHandler,
        IQueryHandler<GetProductByIdQuery, Result<ProductDto>> getByIdHandler,
        ICommandHandler<CreateProductCommand, Result<ProductDto>> createHandler,
        ICommandHandler<UpdateProductCommand, Result<ProductDto>> updateHandler,
        ICommandHandler<DeleteProductCommand, Result<bool>> deleteHandler)
    {
        _getAllHandler = getAllHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
    }

    [McpServerTool(Name = "list_products", Title = "List Products", ReadOnly = true)]
    [Description("Lists all products in the inventory, optionally filtered by a case-insensitive substring on ProductName.")]
    public async Task<string> ListProductsAsync(
        [Description("Optional search term to filter products by ProductName.")] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _getAllHandler.HandleAsync(new GetAllProductsQuery(search), cancellationToken);
        return SerializeResult(result, $"{result.Value?.Count ?? 0} product(s) found.");
    }

    [McpServerTool(Name = "get_product", Title = "Get Product by ID", ReadOnly = true)]
    [Description("Retrieves a single product by its IdProduct GUID.")]
    public async Task<string> GetProductAsync(
        [Description("The GUID of the product (IdProduct).")] string idProduct,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(idProduct, out var parsedId) || parsedId == Guid.Empty)
        {
            return SerializeValidationError($"Invalid IdProduct '{idProduct}'. Provide a valid non-empty GUID.");
        }

        var result = await _getByIdHandler.HandleAsync(new GetProductByIdQuery(parsedId), cancellationToken);
        return SerializeResult(result, "Product retrieved successfully.");
    }

    [McpServerTool(Name = "create_product", Title = "Create Product", Destructive = false)]
    [Description("Creates a new product in the inventory and returns the created product including its generated IdProduct GUID.")]
    public async Task<string> CreateProductAsync(
        [Description("Product name (non-empty, max 200 characters).")] string productName,
        [Description("Quantity in stock (integer >= 0).")] int productAmount,
        [Description("Unit price (decimal >= 0).")] decimal productPrice,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateProductCommand(productName, productAmount, productPrice);
        var result = await _createHandler.HandleAsync(command, cancellationToken);
        return SerializeResult(result, "Product created successfully.");
    }

    [McpServerTool(Name = "update_product", Title = "Update Product", Idempotent = true)]
    [Description("Updates an existing product's ProductName, ProductAmount, and ProductPrice by its IdProduct GUID.")]
    public async Task<string> UpdateProductAsync(
        [Description("The GUID of the product to update (IdProduct).")] string idProduct,
        [Description("Updated product name (non-empty, max 200 characters).")] string productName,
        [Description("Updated quantity in stock (integer >= 0).")] int productAmount,
        [Description("Updated unit price (decimal >= 0).")] decimal productPrice,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(idProduct, out var parsedId) || parsedId == Guid.Empty)
        {
            return SerializeValidationError($"Invalid IdProduct '{idProduct}'. Provide a valid non-empty GUID.");
        }

        var command = new UpdateProductCommand(parsedId, productName, productAmount, productPrice);
        var result = await _updateHandler.HandleAsync(command, cancellationToken);
        return SerializeResult(result, "Product updated successfully.");
    }

    [McpServerTool(Name = "delete_product", Title = "Delete Product", Destructive = true)]
    [Description("Permanently deletes a product from the inventory by its IdProduct GUID.")]
    public async Task<string> DeleteProductAsync(
        [Description("The GUID of the product to delete (IdProduct).")] string idProduct,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(idProduct, out var parsedId) || parsedId == Guid.Empty)
        {
            return SerializeValidationError($"Invalid IdProduct '{idProduct}'. Provide a valid non-empty GUID.");
        }

        var result = await _deleteHandler.HandleAsync(new DeleteProductCommand(parsedId), cancellationToken);
        return SerializeResult(result, $"Product '{parsedId}' deleted successfully.");
    }

    private static string SerializeResult<T>(Result<T> result, string successMessage)
    {
        if (result.IsSuccess)
        {
            return JsonSerializer.Serialize(
                new McpToolResponse<T>(true, successMessage, null, result.Value),
                JsonOptions);
        }

        return JsonSerializer.Serialize(
            new McpToolResponse<object?>(false, result.Error.Message, result.Error.Code, null),
            JsonOptions);
    }

    private static string SerializeValidationError(string message) =>
        JsonSerializer.Serialize(
            new McpToolResponse<object?>(false, message, "validation_error", null),
            JsonOptions);

    private sealed record McpToolResponse<T>(
        bool Success,
        string Message,
        string? ErrorCode,
        T? Data);
}
