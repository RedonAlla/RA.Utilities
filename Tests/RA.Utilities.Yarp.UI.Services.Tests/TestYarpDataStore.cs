using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Tests;

internal sealed class TestYarpDataStore(DbContextOptions<TestYarpDataStore> options) : DbContext(options), IYarpDataStore
{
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
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IYarpDataStore).Assembly);
    }
}
