# RA.Utilities.Yarp.Persistence

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.Persistence.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Persistence/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.Persistence.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Persistence/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Provides a data-store-backed proxy configuration provider for **YARP** (Yet Another Reverse Proxy).
Routes and clusters persisted through `RA.Utilities.Yarp.Entities.IYarpDataStore` are mapped to YARP configuration at runtime, so the proxy configuration lives in your database instead of `appsettings.json`.

Ships `LoadFromDataBase()`, an extension on YARP's `IReverseProxyBuilder`, and `DataStoreProxyConfigProvider`, the `IProxyConfigProvider` implementation behind it.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.Persistence
```

Or through the NuGet Package Manager in Visual Studio.

Requires **.NET 10.0**, **YARP** (`Yarp.ReverseProxy`), and an `IYarpDataStore` implementation such as [RA.Utilities.Yarp.EfSqlite](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/).

## Usage

Register a data store, then load the proxy configuration from it:

```csharp
using RA.Utilities.Yarp.EfSqlite.Extensions;
using RA.Utilities.Yarp.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");

builder.Services
    .AddReverseProxy()
    .LoadFromDataBase();

var app = builder.Build();

app.Services.EnsureProxyConfigDatabaseCreated();
app.MapReverseProxy();
app.Run();
```

`LoadFromDataBase()` registers `DataStoreProxyConfigProvider` as the singleton `IProxyConfigProvider` and returns the builder for chaining.

The provider is a singleton resolved by YARP from the root service provider, but it opens a fresh scope every time it loads configuration and resolves `IYarpDataStore` from that scope. Scoped registrations such as `AddYarpSqliteDbContext(...)` therefore work without extra setup.

## What gets mapped

Configuration is read from `IYarpDataStore` when the provider is created and exposed through `IProxyConfig`:

* **Routes** — route ID, order, cluster association (`ClusterId`), authorization, rate limiter, output cache, timeout, and CORS policies, timeout, maximum request body size, metadata, and transforms (ordered by position and grouped by key). Match criteria cover methods, hosts, path, headers (with match mode and case sensitivity), and query parameters.
* **Clusters** — cluster ID, load balancing policy, metadata, destinations (address, health, host, metadata), session affinity (including cookie settings), health checks (passive and active), HTTP client settings (including web proxy), and forwarder request settings.

Optional sections that are missing in the data store map to `null`; destinations, hosts, headers, and query parameters map to empty collections. Unknown enum values for header/query match modes, cookie secure policy, and same-site mode are rejected with `ArgumentOutOfRangeException`.

Each loaded snapshot carries an `IChangeToken`. Reloading rebuilds the snapshot from the data store, swaps the current configuration, and signals the previous token so YARP refreshes its routes and clusters.

> **Note:** The provider does not create or seed the database schema. Create it with the data store of your choice — for example, `EnsureProxyConfigDatabaseCreated()` from `RA.Utilities.Yarp.EfSqlite` — and persist routes and clusters before the proxy starts.
