using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

/// <summary>
/// Manages the HTTP client configuration used to call a cluster's destinations.
/// </summary>
public interface IHttpClientConfigService
{
    /// <summary>
    /// Creates the HTTP client configuration for a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster that will use the configuration.</param>
    /// <param name="request">The HTTP client configuration to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the stored configuration, or an error describing why it could not be created.</returns>
    Task<Result<HttpClientBaseContract>> CreateAsync(
        string clusterId,
        HttpClientBaseContract request,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Gets the HTTP client configuration of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose configuration to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the configuration, or an error describing why it could not be read.</returns>
    Task<Result<HttpClientBaseContract>> GetAsync(string clusterId, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the HTTP client configuration of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose configuration to replace.</param>
    /// <param name="request">The replacement configuration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the configuration could not be replaced.</returns>
    Task<Result> ReplaceAsync(string clusterId, HttpClientBaseContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the HTTP client configuration of a cluster.
    /// </summary>
    /// <param name="clusterId">The identifier of the cluster whose configuration to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the configuration could not be deleted.</returns>
    Task<Result> DeleteAsync(string clusterId, CancellationToken cancellationToken);
}
