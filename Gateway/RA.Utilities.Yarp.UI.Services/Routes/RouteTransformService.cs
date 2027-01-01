using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

namespace RA.Utilities.Yarp.UI.Services.Routes;

internal sealed class RouteTransformService(IYarpDataStore store) : IRouteTransformService
{
    public async Task<Result<RouteTransformContract>> CreateAsync(string routeId, RouteTransformContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteTransformContract>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        bool exists = route.Transforms.Any(transform =>
            transform.Position == request.Position && string.Equals(transform.Key, request.Key, StringComparison.Ordinal));

        if (exists)
            return Result<RouteTransformContract>.Fail(Error.Validation(
                new Dictionary<string, string[]>
                {
                    [nameof(RouteTransformContract.Key)] = ["Position and Key must be unique for a route."],
                }));

        route.Transforms.Add(new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = request.Position,
            Key = request.Key,
            Value = request.Value,
        });

        await store.SaveChangesAsync(cancellationToken);

        return Result<RouteTransformContract>.Success(request);
    }

    public async Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Transforms.Count == 0)
            return Result.Fail(Error.NotFound($"Route '{routeId}' has no transforms."));

        route.Transforms.Clear();
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private RouteTransformEntity GetRouteTransformEntity(List<RouteTransformEntity> transforms, int position, string key) =>
        transforms.FirstOrDefault(transform => transform.Position == position && string.Equals(transform.Key, key, StringComparison.Ordinal));

    public async Task<Result> DeleteAsync(string routeId, int position, string key, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteTransformEntity? entry = GetRouteTransformEntity(route.Transforms, position, key);

        if (entry is null)
            return Result.Fail(Error.NotFound($"Transform at position {position} with key '{key}' was not found for route '{routeId}'."));

        route.Transforms.Remove(entry);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<RouteTransformContract>> GetAsync(string routeId, int position, string key, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteTransformContract>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteTransformEntity? entry = GetRouteTransformEntity(route.Transforms, position, key);

        if (entry is null)
            return Result<RouteTransformContract>.Fail(Error.NotFound($"Transform at position {position} with key '{key}' was not found for route '{routeId}'."));

        return Result<RouteTransformContract>.Success(new RouteTransformContract
        {
            Position = entry.Position,
            Key = entry.Key,
            Value = entry.Value,
        });
    }

    public async Task<Result<IReadOnlyList<RouteTransformContract>>> ListAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<IReadOnlyList<RouteTransformContract>>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Transforms.Count == 0)
            return Result<IReadOnlyList<RouteTransformContract>>.Fail(Error.NotFound($"Route '{routeId}' has no transforms."));

        RouteTransformContract[] transforms = [.. route.Transforms
            .OrderBy(transform => transform.Position)
            .ThenBy(transform => transform.Key, StringComparer.Ordinal)
            .Select(transform => new RouteTransformContract
            {
                Position = transform.Position,
                Key = transform.Key,
                Value = transform.Value,
            })];

        return Result<IReadOnlyList<RouteTransformContract>>.Success(transforms);
    }

    public async Task<Result> ReplaceAllAsync(string routeId, RouteTransformContract[] transforms, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Transforms.Count == 0)
            return Result.Fail(Error.NotFound($"Route '{routeId}' has no transforms."));

        route.Transforms.Clear();

        route.Transforms.AddRange(transforms.Select(transform => new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = transform.Position,
            Key = transform.Key,
            Value = transform.Value,
        }));

        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string routeId, int position, string key, RouteTransformUpdateContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Transforms)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteTransformEntity? entry = GetRouteTransformEntity(route.Transforms, position, key);

        if (entry is null)
            return Result.Fail(Error.NotFound($"Transform at position {position} with key '{key}' was not found for route '{routeId}'."));

        entry.Value = request.Value;
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
