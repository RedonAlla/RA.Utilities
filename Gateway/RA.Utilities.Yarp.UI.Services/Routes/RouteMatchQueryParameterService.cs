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

internal sealed class RouteMatchQueryParameterService(IYarpDataStore store) : IRouteMatchQueryParameterService
{
    public async Task<Result<RouteQueryParameterBaseContract>> CreateAsync(string routeId, RouteQueryParameterBaseContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.QueryParameters)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteQueryParameterBaseContract>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Match.QueryParameters.Any(parameter =>
            string.Equals(parameter.Name, request.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Result<RouteQueryParameterBaseContract>.Fail(Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(RouteQueryParameterBaseContract.Name)] = ["Name must be unique (case-insensitive)."],
            }));
        }

        route.Match.QueryParameters.Add(new RouteQueryParameterEntity
        {
            RouteMatchId = route.Match.Id,
            Name = request.Name,
            Values = request.Values?.ToList(),
            Mode = request.Mode ?? QueryParameterMatchMode.Exact,
            IsCaseSensitive = request.IsCaseSensitive ?? false,
        });

        await store.SaveChangesAsync(cancellationToken);

        return Result<RouteQueryParameterBaseContract>.Success(new RouteQueryParameterBaseContract
        {
            Name = request.Name,
            Values = request.Values,
            Mode = request.Mode ?? QueryParameterMatchMode.Exact,
            IsCaseSensitive = request.IsCaseSensitive ?? false,
        });
    }

    public async Task<Result> DeleteAsync(string routeId, string name, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.QueryParameters)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteQueryParameterEntity? parameter = route.Match.QueryParameters.FirstOrDefault(parameter =>
            string.Equals(parameter.Name, name, StringComparison.OrdinalIgnoreCase));

        if (parameter is null)
            return Result.Fail(Error.NotFound($"Query parameter match '{name}' was not found for route '{routeId}'."));

        route.Match.QueryParameters.Remove(parameter);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<RouteQueryParameterBaseContract>> GetAsync(string routeId, string name, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.QueryParameters)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<RouteQueryParameterBaseContract>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteQueryParameterEntity? parameter = route.Match.QueryParameters.FirstOrDefault(parameter =>
            string.Equals(parameter.Name, name, StringComparison.OrdinalIgnoreCase));

        if (parameter is null)
            return Result<RouteQueryParameterBaseContract>.Fail(Error.NotFound($"Query parameter match '{name}' was not found for route '{routeId}'."));

        return Result<RouteQueryParameterBaseContract>.Success(new RouteQueryParameterBaseContract
        {
            Name = parameter.Name,
            Values = parameter.Values?.ToArray(),
            Mode = parameter.Mode,
            IsCaseSensitive = parameter.IsCaseSensitive,
        });
    }

    public async Task<Result> UpdateAsync(string routeId, string name, RouteQueryParameterUpdateContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Match.QueryParameters)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteQueryParameterEntity? parameter = route.Match.QueryParameters.FirstOrDefault(parameter =>
            string.Equals(parameter.Name, name, StringComparison.OrdinalIgnoreCase));

        if (parameter is null)
            return Result.Fail(Error.NotFound($"Query parameter match '{name}' was not found for route '{routeId}'."));

        parameter.Values = request.Values?.ToList();
        parameter.Mode = request.Mode ?? QueryParameterMatchMode.Exact;
        parameter.IsCaseSensitive = request.IsCaseSensitive ?? false;
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
