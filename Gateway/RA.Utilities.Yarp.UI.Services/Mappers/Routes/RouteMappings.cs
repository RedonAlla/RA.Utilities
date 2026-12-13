using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Routes;

internal static class RouteMappings
{
    public static RouteEntity ToEntity(RouteContract request, string routeId, Guid? clusterId)
    {
        var id = Guid.NewGuid();

        return new RouteEntity
        {
            Id = id,
            RouteId = routeId,
            Match = ToMatch(request.Match!),
            Order = request.Order,
            ClusterId = clusterId,
            AuthorizationPolicy = request.AuthorizationPolicy,
            RateLimiterPolicy = request.RateLimiterPolicy,
            OutputCachePolicy = request.OutputCachePolicy,
            TimeoutPolicy = request.TimeoutPolicy,
            Timeout = request.Timeout,
            CorsPolicy = request.CorsPolicy,
            MaxRequestBodySize = request.MaxRequestBodySize,
            Metadata = ToMetadata(request.Metadata, id),
            Transforms = ToTransforms(request.Transforms, id),
        };
    }

    public static List<RouteMetadataEntity> ToMetadata(Dictionary<string, string>? metadata, Guid routeEntityId) =>
        metadata is null
            ? []
            : [.. metadata
                .Select(pair => new RouteMetadataEntity
                {
                    RouteId = routeEntityId,
                    Key = pair.Key,
                    Value = pair.Value,
                })];

    public static List<RouteTransformEntity> ToTransforms(
        IEnumerable<Dictionary<string, string>>? transforms,
        Guid routeEntityId) =>
        transforms is null
            ? []
            : [.. transforms
                .SelectMany((transform, position) => transform.Select(pair => new RouteTransformEntity
                {
                    RouteId = routeEntityId,
                    Position = position,
                    Key = pair.Key,
                    Value = pair.Value,
                }))];

    public static List<RouteHostEntity> ToHosts(RouteMatchBaseContract match) =>
        [.. (match.Hosts ?? [])
            .Select(host => new RouteHostEntity
            {
                Host = host,
            })];

    public static List<RouteQueryParameterEntity> ToQueryParameters(RouteMatchBaseContract match) =>
        [.. (match.QueryParameters ?? [])
            .Select(parameter => new RouteQueryParameterEntity
            {
                Name = parameter.Name,
                Values = parameter.Values?.ToList(),
                Mode = parameter.Mode ?? QueryParameterMatchMode.Exact,
                IsCaseSensitive = parameter.IsCaseSensitive ?? false,
            })];

    public static List<RouteHeaderEntity> ToHeaders(RouteMatchBaseContract match) =>
        [.. (match.Headers ?? [])
            .Select(header => new RouteHeaderEntity
            {
                Name = header.Name,
                Values = header.Values?.ToList(),
                Mode = header.Mode ?? HeaderMatchMode.ExactHeader,
                IsCaseSensitive = header.IsCaseSensitive ?? false,
            })];

    private static RouteMatchEntity ToMatch(RouteMatchBaseContract request) => new()
    {
        Methods = request.Methods?.ToList(),
        Hosts = ToHosts(request),
        Path = request.Path,
        QueryParameters = ToQueryParameters(request),
        Headers = ToHeaders(request),
    };

    public static RouteContract ToContract(RouteEntity route, string? clusterId) => new()
    {
        RouteId = route.RouteId,
        Match = ToMatch(route.Match),
        Order = route.Order,
        ClusterId = clusterId,
        AuthorizationPolicy = route.AuthorizationPolicy,
        RateLimiterPolicy = route.RateLimiterPolicy,
        OutputCachePolicy = route.OutputCachePolicy,
        TimeoutPolicy = route.TimeoutPolicy,
        Timeout = route.Timeout,
        CorsPolicy = route.CorsPolicy,
        MaxRequestBodySize = route.MaxRequestBodySize,
        Metadata = ToMetadata(route.Metadata),
        Transforms = ToTransforms(route.Transforms),
    };

    public static Dictionary<string, string>? ToMetadata(IEnumerable<RouteMetadataEntity> metadata)
    {
        var entries = metadata.ToList();

        return entries.Count == 0
            ? null
            : entries.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);
    }

    public static Dictionary<string, string>[]? ToTransforms(IEnumerable<RouteTransformEntity> transforms)
    {
        var entries = transforms.ToList();

        return entries.Count == 0
            ? null
            : [.. entries
                .GroupBy(transform => transform.Position)
                .OrderBy(group => group.Key)
                .Select(group => group.ToDictionary(
                    transform => transform.Key,
                    transform => transform.Value,
                    StringComparer.Ordinal)
                )];
    }

    private static RouteMatchBaseContract ToMatch(RouteMatchEntity match) => new()
    {
        Methods = match.Methods?.ToArray(),
        Hosts = match.Hosts.Count == 0 ? null : [.. match.Hosts.Select(host => host.Host)],
        Path = match.Path,
        Headers = [.. match.Headers
            .Select(header => new RouteHeaderBaseContract
            {
                Name = header.Name,
                Values = header.Values?.ToArray(),
                Mode = header.Mode,
                IsCaseSensitive = header.IsCaseSensitive,
            })],
        QueryParameters = [.. match.QueryParameters
            .Select(parameter => new RouteQueryParameterBaseContract
            {
                Name = parameter.Name,
                Values = parameter.Values?.ToArray(),
                Mode = parameter.Mode,
                IsCaseSensitive = parameter.IsCaseSensitive,
            })],
    };

    public static RouteEntity ToEntity(RouteContract request, RouteEntity route, Guid? clusterId)
    {
        RouteMatchBaseContract match = request.Match!;

        route.Match.Methods = match.Methods?.ToList();
        route.Match.Path = match.Path;
        route.Match.Hosts.Clear();
        route.Match.Hosts.AddRange(ToHosts(match));
        route.Match.QueryParameters.Clear();
        route.Match.QueryParameters.AddRange(ToQueryParameters(match));
        route.Match.Headers.Clear();
        route.Match.Headers.AddRange(ToHeaders(match));

        route.Order = request.Order;
        route.ClusterId = clusterId;
        route.AuthorizationPolicy = request.AuthorizationPolicy;
        route.RateLimiterPolicy = request.RateLimiterPolicy;
        route.OutputCachePolicy = request.OutputCachePolicy;
        route.TimeoutPolicy = request.TimeoutPolicy;
        route.Timeout = request.Timeout;
        route.CorsPolicy = request.CorsPolicy;
        route.MaxRequestBodySize = request.MaxRequestBodySize;
        ApplyMetadata(request.Metadata, route);
        ApplyTransforms(request.Transforms, route);

        return route;
    }

    private static void ApplyMetadata(Dictionary<string, string>? metadata, RouteEntity route)
    {
        var removed = new List<RouteMetadataEntity>(route.Metadata);

        foreach ((string? key, string? value) in metadata ?? [])
        {
            RouteMetadataEntity? entry =
                route.Metadata.Find(existing => string.Equals(existing.Key, key, StringComparison.Ordinal));

            if (entry is null)
            {
                route.Metadata.Add(new RouteMetadataEntity
                {
                    RouteId = route.Id,
                    Key = key,
                    Value = value,
                });

                continue;
            }

            entry.Value = value;
            removed.Remove(entry);
        }

        foreach (RouteMetadataEntity orphan in removed)
            route.Metadata.Remove(orphan);
    }

    private static void ApplyTransforms(IEnumerable<Dictionary<string, string>>? transforms, RouteEntity route)
    {
        List<RouteTransformEntity> candidates = ToTransforms(transforms, route.Id);
        var removed = new List<RouteTransformEntity>(route.Transforms);

        foreach (RouteTransformEntity candidate in candidates)
        {
            RouteTransformEntity? entry = route.Transforms.Find(existing =>
                existing.Position == candidate.Position
                && string.Equals(existing.Key, candidate.Key, StringComparison.Ordinal));

            if (entry is null)
            {
                route.Transforms.Add(candidate);
                continue;
            }

            entry.Value = candidate.Value;
            removed.Remove(entry);
        }

        foreach (RouteTransformEntity orphan in removed)
            route.Transforms.Remove(orphan);
    }
}
