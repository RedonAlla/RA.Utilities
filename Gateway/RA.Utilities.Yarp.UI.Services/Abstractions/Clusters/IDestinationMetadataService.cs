using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

/// <summary>
/// Manages the metadata entries of a cluster destination.
/// </summary>
public interface IDestinationMetadataService
{
    /// <summary>
    /// Adds or updates a single metadata entry of a cluster destination.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that owns the destination.</param>
    /// <param name="destinationName">The name of the destination whose metadata to update.</param>
    /// <param name="key">The metadata key to add or update.</param>
    /// <param name="request">The new value of the metadata entry.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be updated.</returns>
    Task<Result> UpdateAsync(
        string clusterId,
        string destinationName,
        string key,
        DestinationMetadataContract request,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Deletes a single metadata entry of a cluster destination.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that owns the destination.</param>
    /// <param name="destinationName">The name of the destination whose metadata to update.</param>
    /// <param name="key">The metadata key to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be deleted.</returns>
    Task<Result> DeleteAsync(
        string clusterId,
        string destinationName,
        string key,
        CancellationToken cancellationToken
    );
}
