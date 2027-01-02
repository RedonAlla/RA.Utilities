using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Tests;

internal static class TestData
{
    public const string ClusterId = "orders-cluster";

    public const string RouteId = "orders-api";

    public static ClusterEntity NewCluster(string clusterId = ClusterId) => new()
    {
        Id = Guid.NewGuid(),
        ClusterId = clusterId,
        LoadBalancingPolicy = "RoundRobin",
    };

    public static DestinationEntity NewDestination(string name = "orders-a", Guid? clusterId = null) => new()
    {
        Id = Guid.NewGuid(),
        ClusterId = clusterId ?? Guid.Empty,
        Name = name,
        Address = $"https://{name}.internal/",
    };

    public static RouteEntity NewRoute(string routeId = RouteId, ClusterEntity? cluster = null) => new()
    {
        Id = Guid.NewGuid(),
        RouteId = routeId,
        ClusterId = cluster?.Id,
        Match = new RouteMatchEntity
        {
            Path = "/api/orders/{**catch-all}",
        },
    };

    public static ClusterContract NewClusterContract(string clusterId = ClusterId) => new()
    {
        ClusterId = clusterId,
        LoadBalancingPolicy = "RoundRobin",
        Destinations =
        [
            new DestinationBaseContract
            {
                Name = "orders-a",
                Address = "https://orders-a.internal/",
            },
        ],
    };

    public static RouteContract NewRouteContract(string routeId = RouteId, string? clusterId = ClusterId) => new()
    {
        RouteId = routeId,
        ClusterId = clusterId,
        Match = new RouteMatchBaseContract
        {
            Path = "/api/orders/{**catch-all}",
        },
    };

    public static Dictionary<string, string> Metadata(params (string Key, string Value)[] entries)
    {
        var metadata = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach ((string key, string value) in entries)
            metadata[key] = value;

        return metadata;
    }

    public static ClusterMetadataMergeContract MetadataMerge(params (string Key, string Value)[] entries) =>
        new()
        {
            Entries = [.. entries.Select(entry => new ClusterMetadataEntryContract
            {
                Key = entry.Key,
                Value = entry.Value,
            })],
        };

    public static RouteMetadataMergeContract RouteMetadataMerge(params (string Key, string Value)[] entries) =>
        new()
        {
            Entries = [.. entries.Select(entry => new RouteMetadataEntryContract
            {
                Key = entry.Key,
                Value = entry.Value,
            })],
        };
}
