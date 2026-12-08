---
title: RA.Utilities.Yarp.EfSqlite
authors: [RedonAlla]
date: 2026-12-08
---

## Version 10.0.1
![Date Badge](https://img.shields.io/badge/Publish-8%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/10.0.1)

`YarpSqliteDbContext` implements the new `RA.Utilities.Yarp.Entities` 10.0.1 interface members, so it keeps working with the expanded `IYarpDataStore`.

<!-- truncate -->

### ✨ New Features

* **Full `IYarpDataStore` surface**: `YarpSqliteDbContext` now exposes the `Destinations`, `HealthChecks`, `HttpClients`, `SessionAffinity`, and `ForwarderRequests` sets alongside the existing members, so every entity set can be queried through the interface.
* **Updated dependency**: references `RA.Utilities.Yarp.Entities` 10.0.1, which adds those five `DbSet` members to `IYarpDataStore`.

### 📝 Notes

* No schema changes: the tables, indexes, and cascade behavior are unchanged, so existing SQLite databases and `SeedProxyConfigDatabase()` output remain valid.

## Version 10.0.0
![Date Badge](https://img.shields.io/badge/Publish-7%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/10.0.0)

Initial release of `RA.Utilities.Yarp.EfSqlite`, a SQLite-backed persistence layer for YARP configuration built on `RA.Utilities.Yarp.Entities`.

<!-- truncate -->

### ✨ New Features

* **`YarpSqliteDbContext`**: A sealed, internal EF Core `DbContext` implementing `IYarpDataStore`, with DbSets for clusters, cluster and destination metadata, routes, route metadata, route transforms, and active health checks.
* **Automatic configurations**: `OnModelCreating` applies every Fluent API configuration from `RA.Utilities.Yarp.Entities`, mapping all 19 tables, unique indexes, and cascade behavior without consumer setup.
* **DI registration**: `AddYarpSqliteDbContext(connectionString)` registers the context with `UseSqlite` and wires `IYarpDataStore` to the same scoped instance; null or empty connection strings throw `ArgumentException`.
* **Database initialization**: `EnsureProxyConfigDatabaseCreated()` creates the schema via `Database.EnsureCreated()`, and `SeedProxyConfigDatabase()` inserts sample `orders-cluster`/`payments-cluster` configuration when the database is empty.

### 📚 Documentation

* [Package documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/): getting started, core concepts, how-to guides, and configuration reference.
* [Extensions documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/Extensions/): the DI registration and database initialization extension methods.
* [Troubleshooting & FAQ](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/troubleshooting): common schema, seeding, and in-memory database issues.

### 📝 Notes

* Requires .NET 10.0 and EF Core 10; references `Microsoft.EntityFrameworkCore.Sqlite`.
* The `DbContext` is internal — use the DI extensions and `IYarpDataStore`.
* `EnsureCreated()` builds the schema once; it does not apply incremental migrations.
