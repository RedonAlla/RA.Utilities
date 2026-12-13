using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

/// <summary>
/// Manages the request header matches of a route.
/// </summary>
public interface IRouteMatchHeaderService
{
    /// <summary>
    /// Lists the header matches of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose header matches to list.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the header matches, or an error describing why they could not be read.</returns>
    Task<Result<IReadOnlyList<RouteHeaderBaseContract>>> ListAsync(
        string routeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Gets a header match of a route by header name.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose header match to get.</param>
    /// <param name="name">The name of the header to get.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the header match, or an error describing why it could not be read.</returns>
    Task<Result<RouteHeaderBaseContract>> GetAsync(
        string routeId,
        string name,
        CancellationToken cancellationToken);

    /// <summary>
    /// Creates a header match on a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that will own the header match.</param>
    /// <param name="request">The header match to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result containing the created header match, or an error describing why it could not be created.</returns>
    Task<Result<RouteHeaderBaseContract>> CreateAsync(
        string routeId,
        RouteHeaderBaseContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Updates the matching criteria of an existing header match.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the header match.</param>
    /// <param name="name">The name of the header match to update.</param>
    /// <param name="request">The replacement matching criteria.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the header match could not be updated.</returns>
    Task<Result> UpdateAsync(
        string routeId,
        string name,
        RouteHeaderUpdateContract request,
        CancellationToken cancellationToken);

    /// <summary>
    /// Replaces all header matches of a route with the supplied matches.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose header matches to replace.</param>
    /// <param name="headers">The replacement header matches.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the header matches could not be replaced.</returns>
    Task<Result> ReplaceAllAsync(
        string routeId,
        RouteHeaderBaseContract[] headers,
        CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a header match from a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route that owns the header match.</param>
    /// <param name="name">The name of the header match to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the header match could not be deleted.</returns>
    Task<Result> DeleteAsync(string routeId, string name, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes all header matches of a route.
    /// </summary>
    /// <param name="routeId">The identifier of the route whose header matches to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or an error describing why the header matches could not be deleted.</returns>
    Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken);
}
