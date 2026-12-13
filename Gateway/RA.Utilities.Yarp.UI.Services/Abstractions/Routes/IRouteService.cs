using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

/// <summary>
/// Manages the routes configured on the gateway.
/// </summary>
public interface IRouteService
{
    /// <summary>
    /// Lists all routes.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the routes, or an error describing why they could not be read.</returns>
    Task<Result<IReadOnlyList<RouteContract>>> ListAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Gets a route by its identifier.
    /// </summary>
    /// <param name="routeId">The identifier of the route to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the route, or an error describing why it could not be read.</returns>
    Task<Result<RouteContract>> GetAsync(string routeId, CancellationToken cancellationToken);

    /// <summary>
    /// Creates a route.
    /// </summary>
    /// <param name="request">The route to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the created route, or an error describing why it could not be created.</returns>
    Task<Result<RouteContract>> CreateAsync(RouteContract request, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces an existing route.
    /// </summary>
    /// <param name="routeId">The identifier of the route to replace.</param>
    /// <param name="request">The replacement route configuration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the route could not be replaced.</returns>
    Task<Result> ReplaceAsync(
        string routeId,
        RouteContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the route could not be deleted.</returns>
    Task<Result> DeleteAsync(string routeId, CancellationToken cancellationToken);
}
