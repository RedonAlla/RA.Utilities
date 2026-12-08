---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# IYarpDataStore

Persistence abstraction for YARP configuration. Implement it on your `DbContext` to expose the entity sets and the
save operation used to read and write configuration.

## Members

| Member | Type | Description |
|---|---|---|
| `Clusters` | `DbSet<ClusterEntity>` | Cluster entities. |
| `ClusterMetadata` | `DbSet<ClusterMetadataEntity>` | Cluster metadata entries. |
| `Destinations` | `DbSet<DestinationEntity>` | Destination entities. |
| `DestinationMetadata` | `DbSet<DestinationMetadataEntity>` | Destination metadata entries. |
| `Routes` | `DbSet<RouteEntity>` | Route entities. |
| `RouteMetadata` | `DbSet<RouteMetadataEntity>` | Route metadata entries. |
| `RouteTransforms` | `DbSet<RouteTransformEntity>` | Route transform entries. |
| `HealthChecks` | `DbSet<HealthCheckEntity>` | Health check configurations. |
| `HttpClients` | `DbSet<HttpClientEntity>` | HTTP client configurations. |
| `SessionAffinity` | `DbSet<SessionAffinityEntity>` | Session affinity configurations. |
| `ActiveHealthChecks` | `DbSet<ActiveHealthCheckEntity>` | Active health check configurations. |
| `ForwarderRequests` | `DbSet<ForwarderRequestEntity>` | Forwarder request configurations. |
| `SaveChangesAsync` | `Task<int> SaveChangesAsync(CancellationToken)` | Persists pending changes. |

Entity types without a dedicated member — route match criteria (hosts, headers, query parameters), session affinity
cookies, passive health checks, and web proxies — are reachable through navigations from the exposed sets and are
tracked by EF Core automatically.

## Usage Example

```csharp showLineNumbers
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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RouteEntity).Assembly);
    }
}
```

`DbContext.SaveChangesAsync(CancellationToken)` is inherited and satisfies the interface member; you do not need to
declare it explicitly.
