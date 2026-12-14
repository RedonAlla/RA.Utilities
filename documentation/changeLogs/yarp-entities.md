---
title: RA.Utilities.Yarp.Entities
authors: [RedonAlla]
date: 2026-12-13
---

## Version 10.0.2
![Date Badge](https://img.shields.io/badge/Publish-13%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.2-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Entities/10.0.2)

Route match headers and query parameters now have unique indexes, so duplicate match criteria cannot be persisted.

<!-- truncate -->

### 🐛 Bug Fixes

* **Unique match criteria names**: `RouteHeaders` and `RouteQueryParameters` now have unique indexes on (`RouteMatchId`, `Name`), so a route match can no longer persist two headers or two query parameters with the same name. Databases created with `EnsureCreated` before this change are not modified — recreate the schema or add the indexes manually.

## Version 10.0.1
![Date Badge](https://img.shields.io/badge/Publish-8%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Entities/10.0.1)

`IYarpDataStore` now exposes every entity set the package persists, adding `Destinations`, `HealthChecks`, `HttpClients`, `SessionAffinity`, and `ForwarderRequests` to the existing members.

<!-- truncate -->

### ⚠️ Breaking Changes

* **`IYarpDataStore` gained five `DbSet` members**: custom implementations no longer compile until they add the new properties. **Migration**: declare each property as `=> Set<TEntity>()`, the same pattern as the existing members. No schema changes are required.

```csharp
+ public DbSet<DestinationEntity> Destinations => Set<DestinationEntity>();
+ public DbSet<HealthCheckEntity> HealthChecks => Set<HealthCheckEntity>();
+ public DbSet<HttpClientEntity> HttpClients => Set<HttpClientEntity>();
+ public DbSet<SessionAffinityEntity> SessionAffinity => Set<SessionAffinityEntity>();
+ public DbSet<ForwarderRequestEntity> ForwarderRequests => Set<ForwarderRequestEntity>();
```

### ✨ New Features

* **Complete data-store surface**: `IYarpDataStore` now exposes all twelve sets — `Clusters`, `ClusterMetadata`, `Destinations`, `DestinationMetadata`, `Routes`, `RouteMetadata`, `RouteTransforms`, `HealthChecks`, `HttpClients`, `SessionAffinity`, `ActiveHealthChecks`, and `ForwarderRequests` — so destinations and the one-to-one cluster policies can be queried directly instead of only through navigations. See the updated [`IYarpDataStore` documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/IYarpDataStore).

## Version 10.0.0
![Date Badge](https://img.shields.io/badge/Publish-6%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Entities/10.0.0)

Initial release of `RA.Utilities.Yarp.Entities`, providing a strongly typed EF Core model for storing YARP configuration in a database.

<!-- truncate -->

### ✨ New Features

* **Route model**: `RouteEntity`, `RouteMatchEntity`, `RouteHostEntity`, `RouteHeaderEntity`, and `RouteQueryParameterEntity` model path, host, header, query parameter, and method matching, plus policies, timeouts, and request body limits.
* **Route details**: `RouteMetadataEntity` stores arbitrary key-value metadata; `RouteTransformEntity` stores transform dictionaries keyed by position.
* **Cluster model**: `ClusterEntity` and `DestinationEntity` model upstream groups and destinations with load-balancing, metadata, and host overrides.
* **Cluster policies**: `SessionAffinityEntity`/`SessionAffinityCookieEntity`, `HealthCheckEntity`/`ActiveHealthCheckEntity`/`PassiveHealthCheckEntity`, `HttpClientEntity`/`WebProxyEntity`, and `ForwarderRequestEntity` model the remaining YARP cluster configuration.
* **Typed enums**: `HeaderMatchMode`, `QueryParameterMatchMode`, `CookieSecurePolicy`, and `SameSiteMode` in `RA.Utilities.Yarp.Entities.Enums`; cookie enums persist as strings.
* **EF Core configurations**: Internal Fluent API configurations define table names, keys, unique indexes, cascade behavior, and column lengths. Apply them with `modelBuilder.ApplyConfigurationsFromAssembly(typeof(RouteEntity).Assembly)`.
* **`IYarpDataStore`**: A persistence abstraction exposing the cluster, route, metadata, transform, and active health check sets plus `SaveChangesAsync(CancellationToken)`.

### 📚 Documentation

* [Entities documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Entities/): index page with the route-graph and cluster-graph overview, plus one page per entity with properties and usage examples.
* [Enums documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Enums/): index page summarizing the four enums, their storage, and usage, plus one page per enum with every member and numeric value.
* [Configurations documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Configurations/): index page describing each internal EF Core mapping, plus unique indexes, delete behavior, and column constraints for every entity.

### 📝 Notes

* Requires .NET 10.0 and EF Core 10; any relational EF Core provider is supported.
* The package defines the persistence model only. Mapping stored configuration back into YARP runtime options is application code.
