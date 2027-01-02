using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

/// <summary>
/// Manages the metadata entries of a cluster.
/// </summary>
public interface IClusterMetadataService
{
    /// <summary>
    /// Gets all metadata entries of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the metadata entries, or an error describing why they could not be read.</returns>
    Task<Result<Dictionary<string, string>>> GetAsync(string clusterId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds or updates the supplied metadata entries, keeping existing entries that are not part of the request.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to merge.</param>
    /// <param name="request">The entries to add or update. Keys must be unique within the request.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the merged metadata entries, or an error describing why they could not be merged.</returns>
    Task<Result<Dictionary<string, string>>> MergeAsync(string clusterId, ClusterMetadataMergeContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces all metadata entries of a cluster with the supplied entries.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to replace.</param>
    /// <param name="metadata">The replacement metadata entries.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the metadata could not be replaced.</returns>
    Task<Result> ReplaceAsync(string clusterId, Dictionary<string, string> metadata, CancellationToken cancellationToken);

    /// <summary>
    /// Adds or updates a single metadata entry of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to update.</param>
    /// <param name="key">The metadata key to add or update.</param>
    /// <param name="request">The new value of the metadata entry.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be updated.</returns>
    Task<Result> UpdateAsync(string clusterId, string key, ClusterMetadataContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all metadata entries of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the metadata could not be deleted.</returns>
    Task<Result> DeleteAllAsync(string clusterId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a single metadata entry of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose metadata to update.</param>
    /// <param name="key">The metadata key to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be deleted.</returns>
    Task<Result> DeleteAsync(string clusterId, string key, CancellationToken cancellationToken);
}
