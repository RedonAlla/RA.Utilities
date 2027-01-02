using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;
using RA.Utilities.Yarp.UI.Services.Mappers.Routes;

namespace RA.Utilities.Yarp.UI.Services.Routes;

internal sealed class RouteMetadataService(
    IYarpDataStore store,
    IValidator<RouteMetadataMergeContract> metadataValidator) : IRouteMetadataService
{
    public async Task<Result> DeleteAllAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Metadata.Count == 0)
            return Result.Fail(Error.NotFound($"Route '{routeId}' has no metadata."));

        route.Metadata.Clear();
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(string routeId, string key, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteMetadataEntity? entry = route.Metadata.FirstOrDefault(entry => entry.Key == key);

        if (entry is null)
            return Result.Fail(Error.NotFound($"Metadata key '{key}' was not found for route '{routeId}'."));

        route.Metadata.Remove(entry);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<Dictionary<string, string>>> GetAsync(string routeId, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<Dictionary<string, string>>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Metadata.Count == 0)
            return Result<Dictionary<string, string>>.Fail(Error.NotFound($"Route '{routeId}' has no metadata."));

        return Result<Dictionary<string, string>>.Success(
            RouteMetadataMappings.ToContract(route.Metadata));
    }

    public async Task<Result<Dictionary<string, string>>> MergeAsync(string routeId, RouteMetadataMergeContract metadata, CancellationToken cancellationToken)
    {
        ValidationResult validation = await metadataValidator.ValidateAsync(metadata, cancellationToken);

        if (!validation.IsValid)
            return Result<Dictionary<string, string>>.Fail(Error.Validation(validation.ToDictionary()));

        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result<Dictionary<string, string>>.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        RouteMetadataMappings.Merge(route, metadata);
        await store.SaveChangesAsync(cancellationToken);

        return Result<Dictionary<string, string>>.Success(
            RouteMetadataMappings.ToContract(route.Metadata));
    }

    public async Task<Result> ReplaceAsync(string routeId, Dictionary<string, string> metadata, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        if (route.Metadata.Count == 0)
            return Result.Fail(Error.NotFound($"Route '{routeId}' has no metadata."));

        RouteMetadataMappings.ToEntity(metadata, route);
        await store.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string routeId, string key, RouteMetadataContract request, CancellationToken cancellationToken)
    {
        RouteEntity? route = await store.Routes
            .Include(route => route.Metadata)
            .SingleOrDefaultAsync(route => route.RouteId == routeId, cancellationToken);

        if (route is null)
            return Result.Fail(Error.NotFound($"Route '{routeId}' was not found."));

        int updated = await store.RouteMetadata
            .Where(m => m.RouteId == route.Id && m.Key == key)
            .ExecuteUpdateAsync(p => p.SetProperty(p => p.Value, p => request.Value), cancellationToken);

        return updated == 0
            ? Result.Fail(Error.NotFound($"Metadata key '{key}' was not found for route '{routeId}'."))
            : Result.Success();
    }
}
