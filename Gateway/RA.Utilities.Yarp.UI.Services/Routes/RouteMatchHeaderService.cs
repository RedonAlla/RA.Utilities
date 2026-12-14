using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

namespace RA.Utilities.Yarp.UI.Services.Routes;

internal sealed class RouteMatchHeaderService(IYarpDataStore store) : IRouteMatchHeaderService
{
    public async Task<Result<RouteHeaderBaseContract>> CreateAsync(string routeId, RouteHeaderBaseContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteHeaderBaseContract>.Fail(Error.NotFound());

        if (route.Match.Headers.Any(header =>
            string.Equals(header.Name, request.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Result<RouteHeaderBaseContract>.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteHeaderBaseContract.Name)] = ["Name must be unique (case-insensitive)."],
            }));
        }

        route.Match.Headers.Add(new RouteHeaderEntity
        {
            RouteMatchId = route.Match.Id,
            Name = request.Name,
            Values = request.Values?.ToList(),
            Mode = request.Mode ?? HeaderMatchMode.ExactHeader,
            IsCaseSensitive = request.IsCaseSensitive ?? false,
        });

        await store.SaveChangesAsync(cancellationToken);

        return Result<RouteHeaderBaseContract>.Success(new RouteHeaderBaseContract
        {
            Name = request.Name,
            Values = request.Values,
            Mode = request.Mode ?? HeaderMatchMode.ExactHeader,
            IsCaseSensitive = request.IsCaseSensitive ?? false,
        });
    }

    public async Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null || route.Match.Headers.Count == 0)
            return Result.Fail(Error.NotFound());

        route.Match.Headers.Clear();
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string routeId, string name, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound());

        RouteHeaderEntity? header = route.Match.Headers.FirstOrDefault(header =>
            string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase));

        if (header is null)
            return Result.Fail(Error.NotFound());

        route.Match.Headers.Remove(header);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<RouteHeaderBaseContract>> GetAsync(string routeId, string name, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteHeaderBaseContract>.Fail(Error.NotFound());

        RouteHeaderEntity? header = route.Match.Headers.FirstOrDefault(header =>
            string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase));

        if (header is null)
            return Result<RouteHeaderBaseContract>.Fail(Error.NotFound());

        return Result<RouteHeaderBaseContract>.Success(new RouteHeaderBaseContract
        {
            Name = header.Name,
            Values = header.Values?.ToArray(),
            Mode = header.Mode,
            IsCaseSensitive = header.IsCaseSensitive,
        });
    }

    public async Task<Result<IReadOnlyList<RouteHeaderBaseContract>>> ListAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null || route.Match.Headers.Count == 0)
            return Result<IReadOnlyList<RouteHeaderBaseContract>>.Fail(Error.NotFound());

        RouteHeaderBaseContract[] headers = [.. route.Match.Headers
            .OrderBy(header => header.Name, StringComparer.Ordinal)
            .Select(header => new RouteHeaderBaseContract
            {
                Name = header.Name,
                Values = header.Values?.ToArray(),
                Mode = header.Mode,
                IsCaseSensitive = header.IsCaseSensitive,
            })];

        return Result<IReadOnlyList<RouteHeaderBaseContract>>.Success(headers);
    }

    public async Task<Result> ReplaceAllAsync(string routeId, RouteHeaderBaseContract[] headers, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null || route.Match.Headers.Count == 0)
            return Result.Fail(Error.NotFound());

        if (headers
            .GroupBy(header => header.Name, StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1))
        {
            return Result.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteHeaderBaseContract.Name)] = ["Names must be unique (case-insensitive)."],
            }));
        }

        route.Match.Headers.Clear();
        route.Match.Headers.AddRange(headers.Select(header => new RouteHeaderEntity
        {
            RouteMatchId = route.Match.Id,
            Name = header.Name,
            Values = header.Values?.ToList(),
            Mode = header.Mode ?? HeaderMatchMode.ExactHeader,
            IsCaseSensitive = header.IsCaseSensitive ?? false,
        }));

        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string routeId, string name, RouteHeaderUpdateContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.Headers)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound());

        RouteHeaderEntity? header = route.Match.Headers.FirstOrDefault(header =>
            string.Equals(header.Name, name, StringComparison.OrdinalIgnoreCase));

        if (header is null)
            return Result.Fail(Error.NotFound());

        header.Values = request.Values?.ToList();
        header.Mode = request.Mode ?? HeaderMatchMode.ExactHeader;
        header.IsCaseSensitive = request.IsCaseSensitive ?? false;
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
