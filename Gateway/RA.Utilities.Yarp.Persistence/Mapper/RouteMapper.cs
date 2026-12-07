using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence.Mapper;

internal static class RouteMapper
{
    public static RouteConfig ToRouteConfig(RouteEntity route) => new()
    {
        RouteId = route.RouteId,
        ClusterId = route.Cluster?.ClusterId,
        Order = route.Order,
        Match = MapMatch(route.Match),
        AuthorizationPolicy = route.AuthorizationPolicy,
        RateLimiterPolicy = route.RateLimiterPolicy,
        OutputCachePolicy = route.OutputCachePolicy,
        TimeoutPolicy = route.TimeoutPolicy,
        Timeout = route.Timeout,
        CorsPolicy = route.CorsPolicy,
        MaxRequestBodySize = route.MaxRequestBodySize,
        Metadata = route.Metadata.Count == 0
            ? null
            : route.Metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal),
        Transforms = ToTransforms(route.Transforms),
    };

    private static RouteMatch MapMatch(RouteMatchEntity match) => new()
    {
        Methods = match.Methods,
        Hosts = match.Hosts.Count == 0 ? null : match.Hosts.Select(host => host.Host).ToList(),
        Path = match.Path,
        QueryParameters = match.QueryParameters
            .Select(parameter => new RouteQueryParameter
            {
                Name = parameter.Name,
                Values = parameter.Values,
                Mode = ToQueryParameterMatchMode(parameter.Mode),
                IsCaseSensitive = parameter.IsCaseSensitive,
            })
            .ToList(),
        Headers = match.Headers
            .Select(header => new RouteHeader
            {
                Name = header.Name,
                Values = header.Values,
                Mode = ToHeaderMatchMode(header.Mode),
                IsCaseSensitive = header.IsCaseSensitive,
            })
            .ToList(),
    };

    private static List<IReadOnlyDictionary<string, string>>? ToTransforms(IEnumerable<RouteTransformEntity> transforms)
    {
        var entries = transforms.ToList();

        return entries.Count == 0
            ? null
            : [.. entries
                .GroupBy(transform => transform.Position)
                .OrderBy(group => group.Key)
                .Select(group => (IReadOnlyDictionary<string, string>)group.ToDictionary(
                    transform => transform.Key,
                    transform => transform.Value,
                    StringComparer.Ordinal)
                )];
    }

    private static QueryParameterMatchMode ToQueryParameterMatchMode(Entities.Enums.QueryParameterMatchMode mode) => mode switch
    {
        Entities.Enums.QueryParameterMatchMode.Exact => QueryParameterMatchMode.Exact,
        Entities.Enums.QueryParameterMatchMode.Contains => QueryParameterMatchMode.Contains,
        Entities.Enums.QueryParameterMatchMode.NotContains => QueryParameterMatchMode.NotContains,
        Entities.Enums.QueryParameterMatchMode.Prefix => QueryParameterMatchMode.Prefix,
        Entities.Enums.QueryParameterMatchMode.Exists => QueryParameterMatchMode.Exists,
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown query parameter match mode."),
    };

    private static HeaderMatchMode ToHeaderMatchMode(Entities.Enums.HeaderMatchMode mode) => mode switch
    {
        Entities.Enums.HeaderMatchMode.ExactHeader => HeaderMatchMode.ExactHeader,
        Entities.Enums.HeaderMatchMode.HeaderPrefix => HeaderMatchMode.HeaderPrefix,
        Entities.Enums.HeaderMatchMode.Contains => HeaderMatchMode.Contains,
        Entities.Enums.HeaderMatchMode.NotContains => HeaderMatchMode.NotContains,
        Entities.Enums.HeaderMatchMode.Exists => HeaderMatchMode.Exists,
        Entities.Enums.HeaderMatchMode.NotExists => HeaderMatchMode.NotExists,
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown header match mode."),
    };
}
