using Microsoft.Extensions.DependencyInjection;
using ProductInventory.Application.Common;
using ProductInventory.Application.Products.Commands;
using ProductInventory.Application.Products.Dtos;
using ProductInventory.Application.Products.Queries;

namespace ProductInventory.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers custom CQRS command and query handlers without external mediator libraries.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateProductCommand, Result<ProductDto>>, CreateProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductCommand, Result<ProductDto>>, UpdateProductCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProductCommand, Result<bool>>, DeleteProductCommandHandler>();

        services.AddScoped<IQueryHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductDto>>>, GetAllProductsQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductByIdQuery, Result<ProductDto>>, GetProductByIdQueryHandler>();

        return services;
    }
}
