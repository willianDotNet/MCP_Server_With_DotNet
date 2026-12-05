namespace ProductInventory.Application.Products.Dtos;

/// <summary>
/// Data transfer representation of a product returned by CQRS handlers, REST APIs, and MCP tools.
/// </summary>
public sealed record ProductDto(
    Guid IdProduct,
    string ProductName,
    int ProductAmount,
    decimal ProductPrice);
