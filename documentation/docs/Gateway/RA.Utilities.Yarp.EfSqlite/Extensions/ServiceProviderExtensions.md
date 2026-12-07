---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.EfSqlite.Extensions
```

# ServiceProviderExtensions

Initializes the SQLite database after the service provider is built: it creates the schema and, optionally, seeds
sample proxy configuration.

## Methods

| Method | Returns | Description |
|---|---|---|
| `EnsureProxyConfigDatabaseCreated()` | `void` | Creates the database and all tables when they do not exist; leaves an existing database untouched. |
| `SeedProxyConfigDatabase()` | `void` | Inserts sample clusters and routes when the database contains no clusters and no routes. |

## How they work

Both methods resolve a **new scope** from the provider and use the scoped SQLite `DbContext`:

- `EnsureProxyConfigDatabaseCreated()` calls `Database.EnsureCreated()`, which builds the full schema from the entity model — the 19 YARP tables, unique indexes, and cascade rules from `RA.Utilities.Yarp.Entities`.
- `SeedProxyConfigDatabase()` calls the internal seeder. If any cluster or route already exists, it returns without changes, so it is safe to call on every startup.

## Seeded Sample Data

| Cluster | Load-balancing policy | Destinations |
|---|---|---|
| `orders-cluster` | `RoundRobin` | `orders-a` (with health URL and `weight=2` metadata), `orders-b` (`weight=1`) |
| `payments-cluster` | `PowerOfTwoChoices` | `payments-a` (with health URL) |

| Route | Match | Target |
|---|---|---|
| `orders-api` | `GET`/`POST` on `/api/orders/{**catch-all}`, `orders.example.com` hosts, `X-Tenant` prefix header, `version` query values `v1`/`v2` | `orders-cluster` |
| `payments-api` | `GET` on `/api/payments/{**catch-all}`, `payments.example.com` host, `X-Api-Key` exists header | `payments-cluster` |

Both routes remove their `/api/...` prefix with a `PathRemovePrefix` transform; `orders-api` also sets a 30-second
`Timeout` and the `Default` authorization policy.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.EfSqlite.Extensions;

var app = builder.Build();

// highlight-start
app.Services.EnsureProxyConfigDatabaseCreated();
app.Services.SeedProxyConfigDatabase();
// highlight-end

app.Run();
```

:::warning In-memory databases
Each call opens its own scope, and therefore its own connection. A `Data Source=:memory:` database disappears with
that connection, so these helpers are intended for file-backed databases. For in-memory tests, use a shared-cache
connection (`Data Source=file:name?mode=memory&cache=shared`) and keep one connection open.
:::

## Related

- [`ServiceCollectionExtensions`](./ServiceCollectionExtensions.md) — register the context first.
- [`IYarpDataStore`](../../RA.Utilities.Yarp.Entities/IYarpDataStore.md) — the store used to query seeded data.
