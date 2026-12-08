# Release Notes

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
![Date Badge](https://img.shields.io/badge/Publish-6%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/10.0.0)

Initial release of `RA.Utilities.Yarp.EfSqlite`, providing a SQLite-backed persistence layer for YARP configuration.

<!-- truncate -->

### ✨ New Features

* **`YarpSqliteDbContext`**: A sealed EF Core `DbContext` implementing `IYarpDataStore` with `DbSet` properties for clusters, cluster and destination metadata, routes, route metadata, route transforms, and active health checks.
* **Automatic configurations**: `OnModelCreating` applies every Fluent API configuration from `RA.Utilities.Yarp.Entities`, mapping all nineteen tables, unique indexes, and cascade behavior without consumer setup.
* **SQLite provider**: References `Microsoft.EntityFrameworkCore.Sqlite`; configure the connection with `UseSqlite`.
* **DI registration**: `AddYarpSqliteDbContext(connectionString)` registers the context and its `IYarpDataStore` abstraction as scoped services from a single connection string; null or empty values throw `ArgumentException`.
* **Database initialization**: `EnsureProxyConfigDatabaseCreated()` creates the schema via `Database.EnsureCreated()`, and `SeedProxyConfigDatabase()` inserts sample `orders-cluster`/`payments-cluster` configuration when the database is empty.

### 📚 Documentation

* [Package documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/): getting started, core concepts, how-to guides, and configuration reference.
* [Extensions documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/Extensions/): index page for the DI registration and database initialization extension methods.
* [Troubleshooting & FAQ](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.EfSqlite/troubleshooting): common schema, seeding, and in-memory database issues.

### 📝 Notes

* Requires .NET 10.0 and EF Core 10.
* The `DbContext` is `internal`, so EF Core migrations cannot target it from your application; create the schema with the initialization helpers or manage the SQLite file yourself.
