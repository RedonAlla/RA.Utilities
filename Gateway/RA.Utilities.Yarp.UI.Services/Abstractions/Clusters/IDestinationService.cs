using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

/// <summary>
/// Manages the destinations of a cluster.
/// </summary>
public interface IDestinationService
{
    /// <summary>
    /// Creates a destination on a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that will own the destination.</param>
    /// <param name="request">The destination to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the name of the created destination, or an error describing why it could not be created.</returns>
    Task<Result<string>> CreateAsync(string clusterId, DestinationBaseContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a destination of a cluster by name.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that owns the destination.</param>
    /// <param name="destinationName">The name of the destination to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the destination, or an error describing why it could not be read.</returns>
    Task<Result<DestinationBaseContract>> GetAsync(string clusterId, string destinationName, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces an existing destination of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that owns the destination.</param>
    /// <param name="destinationName">The name of the destination to replace.</param>
    /// <param name="request">The replacement destination configuration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the destination could not be replaced.</returns>
    Task<Result> ReplaceAsync(
        string clusterId,
        string destinationName,
        DestinationBaseContract request,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Deletes a destination from a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that owns the destination.</param>
    /// <param name="destinationName">The name of the destination to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the destination could not be deleted.</returns>
    Task<Result> DeleteAsync(string clusterId, string destinationName, CancellationToken cancellationToken);
}
