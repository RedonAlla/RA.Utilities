using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Definitions;

internal static class ImportMappings
{
    public static ClusterContract ToClusterContract(string clusterId, ClusterImportContract import) => new()
    {
        ClusterId = clusterId,
        LoadBalancingPolicy = import.LoadBalancingPolicy,
        SessionAffinity = import.SessionAffinity,
        HealthCheck = import.HealthCheck,
        HttpClient = import.HttpClient,
        HttpRequest = import.HttpRequest,
        Metadata = import.Metadata,
        Destinations = import.Destinations?
            .Where(pair => pair.Value is not null)
            .Select(pair => ToDestination(pair.Key, pair.Value))
            .ToArray(),
    };

    public static RouteContract ToRouteContract(string routeId, RouteImportContract import) => new()
    {
        RouteId = routeId,
        Match = import.Match,
        Order = import.Order,
        ClusterId = import.ClusterId,
        AuthorizationPolicy = import.AuthorizationPolicy,
        RateLimiterPolicy = import.RateLimiterPolicy,
        OutputCachePolicy = import.OutputCachePolicy,
        TimeoutPolicy = import.TimeoutPolicy,
        Timeout = import.Timeout,
        CorsPolicy = import.CorsPolicy,
        MaxRequestBodySize = import.MaxRequestBodySize,
        Metadata = import.Metadata,
        Transforms = import.Transforms,
    };

    private static DestinationBaseContract ToDestination(string name, DestinationImportContract import) => new()
    {
        Name = name,
        Address = import.Address!,
        Health = import.Health,
        Metadata = import.Metadata,
        Host = import.Host,
    };
}