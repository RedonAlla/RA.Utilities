---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.Persistence
```

# DataStoreProxyConfigExtensions

Registers the data-store-backed YARP configuration source with the dependency injection container.

## Methods

| Method | Returns | Description |
|---|---|---|
| `LoadFromDataBase()` | `IReverseProxyBuilder` | Registers `DataStoreProxyConfigProvider` as the singleton `IProxyConfigProvider` and returns the builder for chaining. |

## Behavior

- Adds a singleton `IProxyConfigProvider` implemented by `DataStoreProxyConfigProvider`.
- Returns the same `IReverseProxyBuilder`, so the call chains after `AddReverseProxy()`.
- The provider itself is a singleton, but it opens a new scope and resolves `IYarpDataStore` every time it loads
  configuration — scoped stores such as `AddYarpSqliteDbContext(...)` work without extra setup.
- Resolving `IProxyConfigProvider` before an `IYarpDataStore` is registered throws
  `InvalidOperationException`.

:::tip
Call `LoadFromDataBase()` instead of, not alongside, other `IReverseProxyBuilder` configuration sources such as
`LoadFromConfig(...)`. Only the last `IProxyConfigProvider` registration is used.
:::

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.EfSqlite.Extensions;
using RA.Utilities.Yarp.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");

// highlight-start
builder.Services
    .AddReverseProxy()
    .LoadFromDataBase();
// highlight-end

var app = builder.Build();

app.Services.EnsureProxyConfigDatabaseCreated();

app.MapReverseProxy();
app.Run();
```

Persist routes and clusters before startup; the provider reads them when it is created:

```csharp showLineNumbers
using IServiceScope scope = app.Services.CreateScope();
IYarpDataStore db = scope.ServiceProvider.GetRequiredService<IYarpDataStore>();

db.Clusters.Add(cluster);
db.Routes.Add(route);
await db.SaveChangesAsync(CancellationToken.None);
```

## Related

- [Package overview](../index.mdx) — what gets mapped and how the provider loads configuration.
- [`IYarpDataStore`](../../RA.Utilities.Yarp.Entities/IYarpDataStore.md) — the store the provider reads from.
