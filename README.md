# ERP Stock Movement Module

Three independent microservices — **Product**, **Inventory**, **Order** — each with its own database and its own ASP.NET Core Web API. No service shares a database with another.

## Architecture

```
Client
  │
  ├─► Product.WebAPI   (ProductDb)    — product catalog: name, SKU, price
  ├─► Inventory.WebAPI (InventoryDb)  — stock quantity per product
  └─► Order.WebAPI     (OrderDb)      — orders + status
```

**Clean Architecture, same shape in every service:**

```
{Service}.WebAPI            → Controllers, Program.cs
{Service}.Core.Application  → CQRS (MediatR) commands/queries, DTOs
{Service}.Core.Domain       → Entities (plain POCOs) + BaseEntity (Id, CreatedAt, UpdatedAt)
{Service}.Infrastructure    → EF Core, HTTP clients, RabbitMQ registration
```

### How placing an order works

```
1. Order checks the item's price with Product        (HTTP GET)
2. Order checks there's enough stock with Inventory   (HTTP GET)
3. If both checks pass, Order asks Inventory to reserve stock (RabbitMQ)
4. Inventory reserves it in one DB transaction (atomic — can't oversell)
5. Order waits up to 5s for the result, then answers the client
```

- Steps 1–2 are plain HTTP reads — fast rejection for an obviously bad order (unknown product, not enough stock), with zero RabbitMQ traffic.
- Step 3–4 is the only step that actually changes stock, and it goes through RabbitMQ (MassTransit) so the reservation is safe even if two orders race for the same item.
- Step 5: if Inventory answers in time, `POST /api/order` returns **`201 Created`** with the final `Confirmed`/`Rejected` status. If it's slow, the order stays `Pending` and the response falls back to **`202 Accepted`**, with a `message` field explaining why (e.g. Inventory/RabbitMQ unreachable) — poll `GET /api/order/{id}` for the outcome.

### Why it can't oversell

- **Single decrement** (`/api/inventory/decrement`): one SQL `UPDATE ... WHERE QuantityAvailable >= @qty` — no read-then-write gap for a race to slip through.
- **Multi-item order**: all items are decremented inside one DB transaction — if any item is short, the whole order rolls back, nothing is partially decremented.

### Handling duplicate messages

RabbitMQ can redeliver the same message more than once. Inventory remembers every `orderId` it has already reserved stock for (`ProcessedOrders` table) — a redelivered message returns the same result instead of decrementing stock again.

## Tech stack

- .NET 9 / ASP.NET Core Web API
- EF Core 9 (SQL Server)
- MediatR (CQRS)
- MassTransit 8.5.12 + RabbitMQ (event-driven messaging)
- Swagger UI on every service
- `Microsoft.Extensions.Http.Resilience` (retry/resilience on HTTP calls)

## Project structure

```
ERP.sln
docker-compose.yml       → RabbitMQ
services/
  Product/
  Inventory/
  Order/
  Shared/Contracts/      → shared event message types only (no logic)
```

## Setup

### Prerequisites

- .NET 9 SDK
- SQL Server Express (default instance `.\SQLEXPRESS`)
- Docker Desktop (for RabbitMQ)

### 1. Restore and create the databases

```powershell
dotnet restore
dotnet ef database update --project services/Product/Product.Infrastructure --startup-project services/Product/Product.WebAPI
dotnet ef database update --project services/Inventory/Inventory.Infrastructure --startup-project services/Inventory/Inventory.WebAPI
dotnet ef database update --project services/Order/Order.Infrastructure --startup-project services/Order/Order.WebAPI
```

If your SQL Server differs from `.\SQLEXPRESS`, update `ConnectionStrings` in each service's `appsettings.json` first.

### 2. Start RabbitMQ

```powershell
docker-compose up -d
```

Management UI: `http://localhost:15672` (guest/guest).

### 3. Run all three services

```powershell
dotnet run --project services/Product/Product.WebAPI
dotnet run --project services/Inventory/Inventory.WebAPI
dotnet run --project services/Order/Order.WebAPI
```

Or in Visual Studio: open `ERP.sln`, right-click the solution → *Configure Startup Projects* → *Multiple startup projects* → set all three to **Start**.

### Ports

| Service   | HTTPS | Swagger |
|-----------|-------|---------|
| Product   | `https://localhost:7231` | `/swagger` |
| Inventory | `https://localhost:7042` | `/swagger` |
| Order     | `https://localhost:7015` | `/swagger` |

Start Product, Inventory and RabbitMQ before Order — it calls both on every order.

## API reference

### Product
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/product` | Create a product |
| GET | `/api/product/{id}` | Get a product by id |
| GET | `/api/product` | List all products |

### Inventory
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/inventory` | Create a stock record for a product |
| GET | `/api/inventory/{productId}` | Get stock for a product |
| GET | `/api/inventory` | List all stock records |
| POST | `/api/inventory/decrement` | Decrement stock if enough is available (`409` otherwise) |
| POST | `/api/inventory/increment` | Add stock back (manual restock) |

### Order
| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/order` | Create an order (one or many items). Returns `201` with `Confirmed`/`Rejected`, or `202` + `Pending` if Inventory is slow to respond. |
| GET | `/api/order/{id}` | Get an order by id — poll after a `202` |
| GET | `/api/order` | List all orders |

Create Order body takes only `productId` + `quantity` per item — price is always fetched from Product, never trusted from the client. Full schemas are in Swagger on each service.

## Testing it manually

1. `docker-compose up -d`, then start Product, Inventory, Order.
2. Create a product: `POST /api/product` → `{ "name": "...", "sku": "...", "price": 9.99 }`. Note the `id`.
3. Create stock: `POST /api/inventory` → `{ "productId": "<id>", "quantityAvailable": 10 }`.
4. Create an order: `POST /api/order` → `{ "items": [ { "productId": "<id>", "quantity": 3 } ] }`.
   - Enough stock → `201 Created`, `"status": "Confirmed"`.
   - Not enough stock → `201 Created`, `"status": "Rejected"`, nothing decremented.
   - Unknown product → `201 Created`, `"status": "Rejected"` immediately, Inventory never contacted.
   - Inventory slow/down → `202 Accepted`, `"status": "Pending"` — poll `GET /api/order/{id}`.
