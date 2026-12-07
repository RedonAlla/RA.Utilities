---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.EfSqlite.Extensions
```

# ServiceCollectionExtensions

Registers the SQLite-backed YARP configuration store with the dependency injection container.

## Methods

| Method | Returns | Description |
|---|---|---|
| `AddYarpSqliteDbContext(string connectionString)` | `IServiceCollection` | Registers the SQLite `DbContext` and `IYarpDataStore` as scoped services and returns the collection for chaining. |

## Behavior

- Validates the connection string with `ArgumentException.ThrowIfNullOrWhiteSpace` — a null, empty, or whitespace value throws `ArgumentException`.
- Registers the context with `options.UseSqlite(connectionString)`.
- Registers `IYarpDataStore` as a scoped service that resolves to the **same** `DbContext` instance, so entities added through either interface are tracked together.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.EfSqlite.Extensions;

var builder = WebApplication.CreateBuilder(args);

// highlight-next-line
builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");
```

Resolve the store from a scope:

```csharp showLineNumbers
using IServiceScope scope = app.Services.CreateScope();
IYarpDataStore db = scope.ServiceProvider.GetRequiredService<IYarpDataStore>();
```

:::tip
Register once at startup. `AddYarpSqliteDbContext` is idempotent in the sense that repeated registrations simply add
another pair of scoped descriptors; register it only once to avoid duplicate contexts.
:::

## Related

- [`ServiceProviderExtensions`](./ServiceProviderExtensions.md) — create and seed the database after registration.
- [Package overview](../index.mdx) — getting started and core concepts.
