# RA.Utilities.Yarp.Entities

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.Entities.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Entities/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.Entities.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Entities/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Provides a strongly typed **Entity Framework Core entity model for YARP** (Yet Another Reverse Proxy) configuration. Instead of keeping proxy routes and clusters in `appsettings.json`, model them as relational tables that can be created, edited, versioned, and queried through EF Core.

The package ships the entity graph, typed enums, internal Fluent API configurations (table names, keys, unique indexes, cascade behavior, and column lengths), and `IYarpDataStore` — the abstraction your `DbContext` implements to expose and persist the configuration.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.Entities
```

Or through the NuGet Package Manager in Visual Studio.

Requires **.NET 10.0** and **EF Core 10** (referenced as a shipped dependency). Any relational EF Core provider works — SQL Server, PostgreSQL, SQLite, and so on.

## ✨ Entity Model

The model mirrors the YARP configuration document: routes match requests and point at clusters, which own destinations and policies.

| Area | Types | Purpose |
|---|---|---|
| **Routes** | `RouteEntity`, `RouteMatchEntity`, `RouteHostEntity`, `RouteHeaderEntity`, `RouteQueryParameterEntity` | Match incoming requests by method, host, path, headers, and query parameters. |
| **Route details** | `RouteMetadataEntity`, `RouteTransformEntity` | Arbitrary key-value metadata and path/request transform dictionaries (keyed by position). |
| **Clusters** | `ClusterEntity`, `DestinationEntity` | A group of equivalent destinations and load-balancing settings. |
| **Cluster details** | `ClusterMetadataEntity`, `DestinationMetadataEntity` | Arbitrary key-value metadata for clusters and destinations. |
| **Policies** | `SessionAffinityEntity`, `SessionAffinityCookieEntity`, `HealthCheckEntity`, `ActiveHealthCheckEntity`, `PassiveHealthCheckEntity`, `HttpClientEntity`, `WebProxyEntity`, `ForwarderRequestEntity` | Session affinity, active/passive health checks, HTTP client, outbound proxy, and forwarder request settings. |

Matching and cookie behavior are typed through `HeaderMatchMode`, `QueryParameterMatchMode`, `CookieSecurePolicy`, and `SameSiteMode` in the `RA.Utilities.Yarp.Entities.Enums` namespace.

## 🗄️ Persisting the Configuration

Implement `IYarpDataStore` on your `DbContext` and apply the package's configurations:

```csharp
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Entities;

public sealed class YarpDbContext : DbContext, IYarpDataStore
{
    public YarpDbContext(DbContextOptions<YarpDbContext> options) : base(options) { }

    public DbSet<ClusterEntity> Clusters => Set<ClusterEntity>();
    public DbSet<ClusterMetadataEntity> ClusterMetadata => Set<ClusterMetadataEntity>();
    public DbSet<DestinationEntity> Destinations => Set<DestinationEntity>();
    public DbSet<DestinationMetadataEntity> DestinationMetadata => Set<DestinationMetadataEntity>();
    public DbSet<RouteEntity> Routes => Set<RouteEntity>();
    public DbSet<RouteMetadataEntity> RouteMetadata => Set<RouteMetadataEntity>();
    public DbSet<RouteTransformEntity> RouteTransforms => Set<RouteTransformEntity>();
    public DbSet<HealthCheckEntity> HealthChecks => Set<HealthCheckEntity>();
    public DbSet<HttpClientEntity> HttpClients => Set<HttpClientEntity>();
    public DbSet<SessionAffinityEntity> SessionAffinity => Set<SessionAffinityEntity>();
    public DbSet<ActiveHealthCheckEntity> ActiveHealthChecks => Set<ActiveHealthCheckEntity>();
    public DbSet<ForwarderRequestEntity> ForwarderRequests => Set<ForwarderRequestEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // The package's Fluent API configurations are internal to its assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RouteEntity).Assembly);
    }
}
```

`DbContext.SaveChangesAsync(CancellationToken)` already satisfies the interface member, so no extra code is required to persist changes.

## 🧱 Schema Overview

| Table | Notes |
|---|---|
| `Routes` | Unique index on `RouteId`; cascades to match, metadata, and transforms; `ClusterId` uses `SetNull` on cluster delete. |
| `RouteMatches`, `RouteHosts`, `RouteHeaders`, `RouteQueryParameters` | One-to-one with the route; cascade from the match. |
| `RouteMetadata`, `ClusterMetadata`, `DestinationMetadata` | Unique index on the owner id + `Key`. |
| `RouteTransforms` | Unique index on `RouteId` + `Position` + `Key`. |
| `Clusters` | Unique index on `ClusterId`; cascades to destinations, metadata, affinity, health check, HTTP client, and forwarder request. |
| `Destinations` | Cascade from the cluster; cascade to destination metadata. |
| `SessionAffinities`, `SessionAffinityCookies`, `HealthChecks`, `ActiveHealthChecks`, `PassiveHealthChecks`, `HttpClients`, `WebProxies`, `ForwarderRequests` | One-to-one policy tables cascading from their parent. Enums are stored as strings. |

Column lengths are applied through the package's internal configurations (`RouteId`/`ClusterId` 200, addresses up to 2048, hosts 255, paths 1024, enum text 50, and so on).

## 📚 Documentation

Full documentation is available on the [docs site](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/):

| Page | Contents |
|---|---|
| [Entities](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Entities/) | Index page with the route-graph and cluster-graph overview, plus one page per entity with properties and usage examples. |
| [Enums](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Enums/) | Index page summarizing the four enums, their storage, and usage, plus one page per enum with every member and numeric value. |
| [Configurations](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Entities/Configurations/) | Index page describing each internal EF Core mapping, plus unique indexes, delete behavior, and column constraints for every entity. |
