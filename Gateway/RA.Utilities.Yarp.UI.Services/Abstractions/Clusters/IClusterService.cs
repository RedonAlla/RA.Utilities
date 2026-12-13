using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

/// <summary>
/// Manages the clusters configured on the gateway.
/// </summary>
public interface IClusterService
{
    /// <summary>
    /// Lists all clusters.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the clusters, or an error describing why they could not be read.</returns>
    Task<Result<IReadOnlyList<ClusterContract>>> ListAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a cluster by its identifier.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the cluster, or an error describing why it could not be read.</returns>
    Task<Result<ClusterContract>> GetAsync(string clusterId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a cluster.
    /// </summary>
    /// <param name="request">The cluster to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the identifier of the created cluster, or an error describing why it could not be created.</returns>
    Task<Result<string>> CreateAsync(ClusterContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces an existing cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster to replace.</param>
    /// <param name="request">The replacement cluster configuration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the cluster could not be replaced.</returns>
    Task<Result> ReplaceAsync(string clusterId, ClusterContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Partially updates an existing cluster, such as renaming it or changing its load balancing policy.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster to update.</param>
    /// <param name="request">The values to change on the cluster.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the cluster could not be updated.</returns>
    Task<Result> PatchAsync(string clusterId, ClusterPatchContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the cluster could not be deleted.</returns>
    Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken);
}
