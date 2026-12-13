using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

/// <summary>
/// Manages the metadata entries of a route.
/// </summary>
public interface IRouteMetadataService
{
    /// <summary>
    /// Gets all metadata entries of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the metadata entries, or an error describing why they could not be read.</returns>
    Task<Result<Dictionary<string, string>>> GetAsync(string routeId, CancellationToken cancellationToken);

    /// <summary>
    /// Adds or updates the supplied metadata entries, keeping existing entries that are not part of the request.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to merge.</param>
    /// <param name="metadata">The entries to add or update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the merged metadata entries, or an error describing why they could not be merged.</returns>
    Task<Result<Dictionary<string, string>>> MergeAsync(
        string routeId,
        Dictionary<string, string> metadata,
        CancellationToken cancellationToken);

    /// <summary>
    /// Replaces all metadata entries of a route with the supplied entries.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to replace.</param>
    /// <param name="metadata">The replacement metadata entries.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the metadata could not be replaced.</returns>
    Task<Result> ReplaceAsync(
        string routeId,
        Dictionary<string, string> metadata,
        CancellationToken cancellationToken);

    /// <summary>
    /// Adds or updates a single metadata entry of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to update.</param>
    /// <param name="key">The metadata key to add or update.</param>
    /// <param name="request">The new value of the metadata entry.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be updated.</returns>
    Task<Result> UpdateAsync(
        string routeId,
        string key,
        RouteMetadataContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all metadata entries of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the metadata could not be deleted.</returns>
    Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a single metadata entry of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose metadata to update.</param>
    /// <param name="key">The metadata key to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the entry could not be deleted.</returns>
    Task<Result> DeleteAsync(string routeId, string key, CancellationToken cancellationToken);
}
