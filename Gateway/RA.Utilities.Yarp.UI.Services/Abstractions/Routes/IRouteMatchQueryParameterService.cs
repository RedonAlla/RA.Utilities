using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

/// <summary>
/// Manages the request query parameter matches of a route.
/// </summary>
public interface IRouteMatchQueryParameterService
{
    /// <summary>
    /// Gets a query parameter match of a route by parameter name.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose query parameter match to get.</param>
    /// <param name="name">The name of the query parameter to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the query parameter match, or an error describing why it could not be read.</returns>
    Task<Result<RouteQueryParameterBaseContract>> GetAsync(
        string routeId,
        string name,
        CancellationToken cancellationToken);

    /// <summary>
    /// Creates a query parameter match on a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that will own the query parameter match.</param>
    /// <param name="request">The query parameter match to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the created query parameter match, or an error describing why it could not be created.</returns>
    Task<Result<RouteQueryParameterBaseContract>> CreateAsync(
        string routeId,
        RouteQueryParameterBaseContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Updates the matching criteria of an existing query parameter match.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the query parameter match.</param>
    /// <param name="name">The name of the query parameter match to update.</param>
    /// <param name="request">The replacement matching criteria.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the query parameter match could not be updated.</returns>
    Task<Result> UpdateAsync(
        string routeId,
        string name,
        RouteQueryParameterUpdateContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a query parameter match from a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the query parameter match.</param>
    /// <param name="name">The name of the query parameter match to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the query parameter match could not be deleted.</returns>
    Task<Result> DeleteAsync(string routeId, string name, CancellationToken cancellationToken);
}
