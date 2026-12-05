using Microsoft.EntityFrameworkCore;
using ProductInventory.Api.Endpoints;
using ProductInventory.Application;
using ProductInventory.Infrastructure;
using ProductInventory.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Product Inventory API & MCP Server",
        Version = "v1",
        Description = "CQRS-based Product Inventory Minimal API and Model Context Protocol (MCP) server."
    });
});
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

var autoMigrate = app.Configuration.GetValue("Database:AutoMigrate", true);
if (autoMigrate)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var dbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

    logger.LogInformation("Applying pending EF Core migrations for PostgreSQL...");
    await dbContext.Database.MigrateAsync();
    logger.LogInformation("PostgreSQL database is up to date.");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithTags("Health")
    .WithOpenApi();

app.MapProductEndpoints();
app.MapMcp("/mcp");

app.Run();

public partial class Program
{
}
