# Product Inventory MCP Server (.NET 8)

A **.NET 8** Model Context Protocol (MCP) server and REST Minimal API for **Product Inventory Management**, built using **Clean Architecture**, **CQRS** (custom lightweight handlers without MediatR or AutoMapper), **Entity Framework Core 8 + PostgreSQL**, and the official **`ModelContextProtocol.AspNetCore`** SDK.
Use this as a template for your new plugins in GPT, Claude, Gemini and so on, enjoy!

## Architecture

- **`ProductInventory.Domain`**: `Product` aggregate (`IdProduct`, `ProductName`, `ProductAmount`, `ProductPrice`) with invariant validation and `IProductRepository`.
- **`ProductInventory.Application`**: Custom CQRS abstractions (`ICommand<T>`, `ICommandHandler<,>`, `IQuery<T>`, `IQueryHandler<,>`), `Result<T>` pattern, explicit static mappings (`ProductMappings`), and CRUD command/query handlers. No MediatR, no AutoMapper.
- **`ProductInventory.Infrastructure`**: `InventoryDbContext` (EF Core 8 + Npgsql), Fluent API configuration (`products` table with check constraints), EF Core migrations, and `ProductRepository`.
- **`ProductInventory.Api`**:
  - **Minimal APIs** at `/api/products` (and Swagger UI at `/swagger` in Development).
  - **MCP Server** over Streamable HTTP at `/mcp` (`ProductMcpTools`), backed by the exact same scoped CQRS handlers.
- **`ProductInventory.UnitTests`**: xUnit unit tests for domain validation, CQRS handlers, and MCP tools.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker & Docker Compose](https://www.docker.com/products/docker-desktop/) (for local PostgreSQL)

## Quick Start

1. **Start PostgreSQL via Docker Compose:**

   ```bash
   docker compose up -d
   ```

   Wait until the container is healthy (`docker compose ps`).

2. **Run the API & MCP server:**

   ```bash
   dotnet run --project src/ProductInventory.Api
   ```

   On startup, EF Core automatically applies pending migrations (`Database:AutoMigrate = true` in `appsettings.json`).

   - **MCP Endpoint (Streamable HTTP):** `http://localhost:5000/mcp`
   - **REST Minimal API:** `http://localhost:5000/api/products`
   - **Swagger UI (Development):** `http://localhost:5000/swagger`
   - **Health Check:** `http://localhost:5000/health`

## Exposed MCP Tools (`/mcp`)

| Tool Name | Mode | Description | Parameters |
| --- | --- | --- | --- |
| `list_products` | Read-only | Lists all products, optionally filtered by `ProductName` | `search` (optional string) |
| `get_product` | Read-only | Retrieves one product by `IdProduct` | `idProduct` (GUID string) |
| `create_product` | Write | Creates a new product and returns its generated `IdProduct` | `productName`, `productAmount`, `productPrice` |
| `update_product` | Idempotent | Updates an existing product by `IdProduct` | `idProduct`, `productName`, `productAmount`, `productPrice` |
| `delete_product` | Destructive | Deletes a product by `IdProduct` | `idProduct` (GUID string) |

### Example MCP Client Configuration

```json
{
  "mcpServers": {
    "product-inventory": {
      "type": "http",
      "url": "http://localhost:5000/mcp"
    }
  }
}
```

You can also inspect and test tools interactively using the MCP Inspector:

```bash
npx @modelcontextprotocol/inspector http://localhost:5000/mcp
```

### Connecting to Cloud LLMs (e.g., ChatGPT) via ngrok

Cloud-based LLMs such as ChatGPT cannot reach `http://localhost:5000` directly. After starting PostgreSQL and the API, expose port `5000` with [ngrok](https://ngrok.com/) in a separate terminal:

```bash
ngrok http 5000
```

Copy the HTTPS forwarding URL displayed by ngrok and append `/mcp` when configuring the MCP server URL in your LLM client:

```text
https://<your-ngrok-subdomain>.ngrok-free.app/mcp
```

For local testing without authentication configured on the server, select **No authentication** in the client settings.

## Minimal API Endpoints (`/api/products`)

```bash
# Create a product
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"productName":"Mechanical Keyboard","productAmount":25,"productPrice":129.99}'

# List all products (with optional search)
curl "http://localhost:5000/api/products?search=Keyboard"

# Get product by IdProduct
curl http://localhost:5000/api/products/{id}

# Update product
curl -X PUT http://localhost:5000/api/products/{id} \
  -H "Content-Type: application/json" \
  -d '{"productName":"Mechanical Keyboard Pro","productAmount":30,"productPrice":149.99}'

# Delete product
curl -X DELETE http://localhost:5000/api/products/{id}
```

## Running Tests

```bash
dotnet test ServidorMCP.sln
```
