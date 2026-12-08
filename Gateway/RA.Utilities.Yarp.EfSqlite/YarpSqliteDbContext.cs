using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.EfSqlite;

/// <summary>
/// An Entity Framework Core <see cref="DbContext"/> that persists YARP configuration in SQLite.
/// </summary>
internal sealed class YarpSqliteDbContext(DbContextOptions<YarpSqliteDbContext> options) : DbContext(options), IYarpDataStore
{
    /// <inheritdoc />
    public DbSet<ClusterEntity> Clusters => Set<ClusterEntity>();

    /// <inheritdoc />
    public DbSet<ClusterMetadataEntity> ClusterMetadata => Set<ClusterMetadataEntity>();

    /// <inheritdoc />
    public DbSet<DestinationEntity> Destinations => Set<DestinationEntity>();

    /// <inheritdoc />
    public DbSet<DestinationMetadataEntity> DestinationMetadata => Set<DestinationMetadataEntity>();

    /// <inheritdoc />
    public DbSet<RouteEntity> Routes => Set<RouteEntity>();

    /// <inheritdoc />
    public DbSet<RouteMetadataEntity> RouteMetadata => Set<RouteMetadataEntity>();

    /// <inheritdoc />
    public DbSet<RouteTransformEntity> RouteTransforms => Set<RouteTransformEntity>();

    /// <inheritdoc />
    public DbSet<HealthCheckEntity> HealthChecks => Set<HealthCheckEntity>();

    /// <inheritdoc />
    public DbSet<HttpClientEntity> HttpClients => Set<HttpClientEntity>();

    /// <inheritdoc />
    public DbSet<SessionAffinityEntity> SessionAffinity => Set<SessionAffinityEntity>();

    /// <inheritdoc />
    public DbSet<ActiveHealthCheckEntity> ActiveHealthChecks => Set<ActiveHealthCheckEntity>();

    /// <inheritdoc />
    public DbSet<ForwarderRequestEntity> ForwarderRequests => Set<ForwarderRequestEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IYarpDataStore).Assembly);
    }
}
