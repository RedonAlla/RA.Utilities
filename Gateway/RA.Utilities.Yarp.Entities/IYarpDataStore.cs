using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Provides access to YARP configuration entities and persists data store changes.
/// </summary>
public interface IYarpDataStore
{
    /// <summary>
    /// Gets the cluster entities.
    /// </summary>
    DbSet<ClusterEntity> Clusters { get; }

    /// <summary>
    /// Gets the cluster metadata entities.
    /// </summary>
    DbSet<ClusterMetadataEntity> ClusterMetadata { get; }

    /// <summary>
    /// Gets the destination entities.
    /// </summary>
    DbSet<DestinationEntity> Destinations { get; }

    /// <summary>
    /// Gets the destination metadata entities.
    /// </summary>
    DbSet<DestinationMetadataEntity> DestinationMetadata { get; }

    /// <summary>
    /// Gets the route entities.
    /// </summary>
    DbSet<RouteEntity> Routes { get; }

    /// <summary>
    /// Gets the route metadata entities.
    /// </summary>
    DbSet<RouteMetadataEntity> RouteMetadata { get; }

    /// <summary>
    /// Gets the route transform entities.
    /// </summary>
    DbSet<RouteTransformEntity> RouteTransforms { get; }

    /// <summary>
    /// Gets the health check entities.
    /// </summary>
    DbSet<HealthCheckEntity> HealthChecks { get; }

    /// <summary>
    /// Gets the HTTP client entities.
    /// </summary>
    DbSet<HttpClientEntity> HttpClients { get; }

    /// <summary>
    /// Gets the session affinity entities.
    /// </summary>
    DbSet<SessionAffinityEntity> SessionAffinity { get; }

    /// <summary>
    /// Gets the active health check entities.
    /// </summary>
    DbSet<ActiveHealthCheckEntity> ActiveHealthChecks { get; }

    /// <summary>
    /// Gets the forwarder request entities.
    /// </summary>
    DbSet<ForwarderRequestEntity> ForwarderRequests { get; }

    /// <summary>
    /// Persists pending changes to the data store.
    /// </summary>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>The number of state entries written to the data store.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}