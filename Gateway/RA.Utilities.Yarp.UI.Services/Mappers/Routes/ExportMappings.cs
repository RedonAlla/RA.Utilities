using System;
using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Routes;

internal static class ExportMappings
{
    public static ClusterImportContract ToClusterImport(ClusterContract cluster) => new()
    {
        LoadBalancingPolicy = cluster.LoadBalancingPolicy,
        SessionAffinity = cluster.SessionAffinity,
        HealthCheck = cluster.HealthCheck,
        HttpClient = cluster.HttpClient,
        HttpRequest = cluster.HttpRequest,
        Metadata = cluster.Metadata,
        Destinations = cluster.Destinations?
            .ToDictionary(
                destination => destination.Name,
                destination => new DestinationImportContract
                {
                    Address = destination.Address,
                    Health = destination.Health,
                    Metadata = destination.Metadata,
                    Host = destination.Host,
                },
                StringComparer.Ordinal
            ),
    };

    public static RouteImportContract ToRouteImport(RouteContract route) => new()
    {
        Match = route.Match,
        Order = route.Order,
        ClusterId = route.ClusterId,
        AuthorizationPolicy = route.AuthorizationPolicy,
        RateLimiterPolicy = route.RateLimiterPolicy,
        OutputCachePolicy = route.OutputCachePolicy,
        TimeoutPolicy = route.TimeoutPolicy,
        Timeout = route.Timeout,
        CorsPolicy = route.CorsPolicy,
        MaxRequestBodySize = route.MaxRequestBodySize,
        Metadata = route.Metadata,
        Transforms = route.Transforms,
    };
}