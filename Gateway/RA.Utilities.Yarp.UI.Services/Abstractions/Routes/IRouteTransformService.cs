using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

/// <summary>
/// Manages the transform entries of a route.
/// </summary>
public interface IRouteTransformService
{
    /// <summary>
    /// Lists the transform entries of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose transform entries to list.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the transform entries, or an error describing why they could not be read.</returns>
    Task<Result<IReadOnlyList<RouteTransformContract>>> ListAsync(
        string routeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Gets a transform entry of a route by its position and key.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose transform entry to get.</param>
    /// <param name="position">The zero-based index of the transform dictionary that contains the entry.</param>
    /// <param name="key">The transform key to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the transform entry, or an error describing why it could not be read.</returns>
    Task<Result<RouteTransformContract>> GetAsync(
        string routeId,
        int position,
        string key,
        CancellationToken cancellationToken);

    /// <summary>
    /// Creates a transform entry on a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that will own the transform entry.</param>
    /// <param name="request">The transform entry to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the created transform entry, or an error describing why it could not be created.</returns>
    Task<Result<RouteTransformContract>> CreateAsync(
        string routeId,
        RouteTransformContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Updates the value of an existing transform entry.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the transform entry.</param>
    /// <param name="position">The zero-based index of the transform dictionary that contains the entry.</param>
    /// <param name="key">The transform key to update.</param>
    /// <param name="request">The replacement transform value.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the transform entry could not be updated.</returns>
    Task<Result> UpdateAsync(
        string routeId,
        int position,
        string key,
        RouteTransformUpdateContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Replaces all transform entries of a route with the supplied entries.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose transform entries to replace.</param>
    /// <param name="transforms">The replacement transform entries.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the transform entries could not be replaced.</returns>
    Task<Result> ReplaceAllAsync(
        string routeId,
        RouteTransformContract[] transforms,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a transform entry from a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the transform entry.</param>
    /// <param name="position">The zero-based index of the transform dictionary that contains the entry.</param>
    /// <param name="key">The transform key to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the transform entry could not be deleted.</returns>
    Task<Result> DeleteAsync(
        string routeId,
        int position,
        string key,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all transform entries of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose transform entries to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the transform entries could not be deleted.</returns>
    Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken);
}
