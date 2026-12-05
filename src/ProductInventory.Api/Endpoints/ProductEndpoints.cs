using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Commands;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Queries;

namespace ProductInventory.Api.Endpoints;

public sealed record CreateProductRequest(
    string ProductName,
    int ProductAmount,
    decimal ProductPrice);

public sealed record UpdateProductRequest(
    string ProductName,
    int ProductAmount,
    decimal ProductPrice);

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapGet("/", GetAllProductsAsync)
            .WithName("GetAllProducts")
            .WithSummary("Lists all products in inventory, optionally filtered by name.")
            .Produces<IReadOnlyList<ProductDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetProductByIdAsync)
            .WithName("GetProductById")
            .WithSummary("Gets a single product by its IdProduct.")
            .Produces<ProductDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/", CreateProductAsync)
            .WithName("CreateProduct")
            .WithSummary("Creates a new product in inventory.")
            .Produces<ProductDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:guid}", UpdateProductAsync)
            .WithName("UpdateProduct")
            .WithSummary("Updates an existing product by its IdProduct.")
            .Produces<ProductDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", DeleteProductAsync)
            .WithName("DeleteProduct")
            .WithSummary("Deletes an existing product by its IdProduct.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetAllProductsAsync(
        [FromQuery] string? search,
        IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductDto>>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetAllProductsQuery(search), cancellationToken);
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ToErrorResult(result.Error);
    }

    private static async Task<IResult> GetProductByIdAsync(
        Guid id,
        IQueryHandler<GetProductByIdQuery, Result<ProductDto>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetProductByIdQuery(id), cancellationToken);
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ToErrorResult(result.Error);
    }

    private static async Task<IResult> CreateProductAsync(
        CreateProductRequest request,
        ICommandHandler<CreateProductCommand, Result<ProductDto>> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.ProductName,
            request.ProductAmount,
            request.ProductPrice);

        var result = await handler.HandleAsync(command, cancellationToken);
        return result.IsSuccess
            ? Results.Created($"/api/products/{result.Value!.IdProduct}", result.Value)
            : ToErrorResult(result.Error);
    }

    private static async Task<IResult> UpdateProductAsync(
        Guid id,
        UpdateProductRequest request,
        ICommandHandler<UpdateProductCommand, Result<ProductDto>> handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.ProductName,
            request.ProductAmount,
            request.ProductPrice);

        var result = await handler.HandleAsync(command, cancellationToken);
        return result.IsSuccess
            ? Results.Ok(result.Value)
            : ToErrorResult(result.Error);
    }

    private static async Task<IResult> DeleteProductAsync(
        Guid id,
        ICommandHandler<DeleteProductCommand, Result<bool>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new DeleteProductCommand(id), cancellationToken);
        return result.IsSuccess
            ? Results.NoContent()
            : ToErrorResult(result.Error);
    }

    private static IResult ToErrorResult(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Results.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: statusCode);
    }
}
