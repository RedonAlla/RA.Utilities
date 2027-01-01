using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;
using RA.Utilities.Yarp.UI.Services.Mappers;
using RA.Utilities.Yarp.UI.Services.Mappers.Routes;

namespace RA.Utilities.Yarp.UI.Services.Routes;

internal sealed class RouteService(IYarpDataStore store) : IRouteService
{
    public async Task<Result<RouteContract>> CreateAsync(RouteContract request, CancellationToken cancellationToken)
    {
        string routeId = request.RouteId!;

        bool existingRoute = await store.Routes.AnyAsync(route => route.RouteId == routeId, cancellationToken);

        if (existingRoute)
            return Result<RouteContract>.Fail(Error.Conflict($"Route '{routeId}' already exists."));

        Guid? clusterEntityId = await RouteClusterResolver.ResolveAsync(store, request.ClusterId, cancellationToken);

        if (clusterEntityId is null && !string.IsNullOrWhiteSpace(request.ClusterId))
            return Result<RouteContract>.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteContract.ClusterId)] = [$"Cluster '{request.ClusterId}' does not exist."],
            }));

        RouteEntity route = RouteMappings.ToEntity(request, routeId, clusterEntityId);
        store.Routes.Add(route);
        await store.SaveChangesAsync(cancellationToken);

        return Result<RouteContract>.Success(RouteMappings.ToContract(route, request.ClusterId));
    }

    public async Task<Result> DeleteAsync(string routeId, CancellationToken cancellationToken)
    {
        int deleted = await store.Routes
            .Where(route => route.RouteId == routeId)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0
            ? Result.Fail(Error.NotFound($"Route '{routeId}' was not found."))
            : Result.Success();
    }

    public async Task<Result<RouteContract>> GetAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(r => r.Match)
            .ThenInclude(m => m.QueryParameters)
            .Include(r => r.Match)
            .ThenInclude(m => m.Headers)
            .Include(r => r.Match)
            .ThenInclude(m => m.Hosts)
            .Include(r => r.Metadata)
            .Include(r => r.Transforms)
            .SingleOrDefaultAsync(r => r.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteContract>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        string? clusterId = route.ClusterId is { } clusterEntityId
            ? await store.Clusters
                .Where(cluster => cluster.Id == clusterEntityId)
                .Select(cluster => cluster.ClusterId)
                .SingleOrDefaultAsync(cancellationToken)
            : null;

        return Result<RouteContract>.Success(RouteMappings.ToContract(route, clusterId));
    }

    public async Task<Result<IReadOnlyList<RouteContract>>> ListAsync(CancellationToken cancellationToken)
    {
        List<RouteEntity> routes = await store.Routes
            .AsNoTracking()
            .AsSplitQuery()
            .Include(r => r.Match)
            .ThenInclude(m => m.QueryParameters)
            .Include(r => r.Match)
            .ThenInclude(m => m.Headers)
            .Include(r => r.Match)
            .ThenInclude(m => m.Hosts)
            .Include(r => r.Metadata)
            .Include(r => r.Transforms)
            .OrderBy(r => r.RouteId)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, string> clusterIds = await store.Clusters
            .AsNoTracking()
            .ToDictionaryAsync(cluster => cluster.Id, cluster => cluster.ClusterId, cancellationToken);

        return Result<IReadOnlyList<RouteContract>>.Success([.. routes
            .Select(route => RouteMappings.ToContract(
                route,
                route.ClusterId is { } clusterEntityId ? clusterIds.GetValueOrDefault(clusterEntityId) : null))
            ]);
    }

    public async Task<Result> ReplaceAsync(string routeId, RouteContract request, CancellationToken cancellationToken)
    {
        if (request.RouteId != routeId)
            return Result.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteContract.RouteId)] = [$"RouteId in the body must match '{routeId}'."],
            }));

        RouteEntity? route = await store.Routes
            .AsSplitQuery()
            .Include(r => r.Match)
            .ThenInclude(m => m.QueryParameters)
            .Include(r => r.Match)
            .ThenInclude(m => m.Headers)
            .Include(r => r.Match)
            .ThenInclude(m => m.Hosts)
            .Include(r => r.Metadata)
            .Include(r => r.Transforms)
            .SingleOrDefaultAsync(r => r.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        Guid? clusterEntityId = await RouteClusterResolver.ResolveAsync(store, request.ClusterId, cancellationToken);

        if (clusterEntityId is null && !string.IsNullOrWhiteSpace(request.ClusterId))
            return Result.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteContract.ClusterId)] = [$"Cluster '{request.ClusterId}' does not exist."],
            }));

        RouteMappings.ToEntity(request, route, clusterEntityId);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
