# RA.Utilities.Yarp.EfSqlite

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.EfSqlite.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.EfSqlite.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Provides Entity Framework Core configuration for persisting **YARP** (Yet Another Reverse Proxy) configuration in **SQLite**.

Ships `YarpSqliteDbContext`, a SQLite-backed `DbContext` that implements `RA.Utilities.Yarp.Entities.IYarpDataStore` and applies the entity configurations from `RA.Utilities.Yarp.Entities` automatically — every route, cluster, and policy table is mapped for you.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.EfSqlite
```

Or through the NuGet Package Manager in Visual Studio.

Requires **.NET 10.0** and **EF Core 10**.

## Usage

Register the context with the SQLite provider:

```csharp
services.AddYarpSqliteDbContext("Data Source=yarp.db");
```

The extension registers `YarpSqliteDbContext` and its `IYarpDataStore` abstraction as scoped services, resolving to the same instance.

Create the schema and, optionally, seed sample data after the service provider is built:

```csharp
app.Services.EnsureProxyConfigDatabaseCreated();
app.Services.SeedProxyConfigDatabase();
```

`EnsureProxyConfigDatabaseCreated()` calls `Database.EnsureCreated()`. The context calls `ApplyConfigurationsFromAssembly` for `RA.Utilities.Yarp.Entities`, so no `OnModelCreating` overrides are needed. Inject `IYarpDataStore` (or the context directly) to read and persist proxy configuration.

> **Note:** The `DbContext` is `internal`, so EF Core migrations cannot target it from your application; use the initialization helpers or manage the SQLite file yourself. The helpers open a new scope per call, so use a file-backed database rather than `Data Source=:memory:`.

## 📚 Documentation

Full documentation is available on the [docs site](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/):

| Page | Contents |
|---|---|
| [Package overview](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/) | Getting started, core concepts, how-to guides, and configuration reference. |
| [Extensions](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/Extensions/) | Index page for `AddYarpSqliteDbContext`, `EnsureProxyConfigDatabaseCreated`, and `SeedProxyConfigDatabase`. |
| [Troubleshooting & FAQ](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/troubleshooting) | Common schema, seeding, and in-memory database issues. |
