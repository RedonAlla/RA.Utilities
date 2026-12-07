using System;
using System.Linq;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.EfSqlite;

/// <summary>
/// Populates an empty configuration database with sample clusters and routes.
/// </summary>
internal static class DatabaseSeeder
{
    /// <summary>
    /// Seeds sample data when the database contains no clusters and no routes.
    /// </summary>
    public static void Seed(YarpSqliteDbContext db)
    {
        if (db.Clusters.Any() || db.Routes.Any())
            return;

        ClusterEntity ordersCluster = CreateOrdersCluster();
        ClusterEntity paymentsCluster = CreatePaymentsCluster();

        db.Clusters.AddRange(ordersCluster, paymentsCluster);

        db.Routes.AddRange(
            CreateOrdersRoute(ordersCluster.Id),
            CreatePaymentsRoute(paymentsCluster.Id)
        );

        db.SaveChanges();
    }

    private static ClusterEntity CreateOrdersCluster()
    {
        var clusterId = Guid.NewGuid();

        return new ClusterEntity
        {
            Id = clusterId,
            ClusterId = "orders-cluster",
            LoadBalancingPolicy = "RoundRobin",
            Metadata =
            [
                new ClusterMetadataEntity {
                    Id = Guid.NewGuid(),
                    ClusterId = clusterId,
                    Key = "team",
                    Value = "checkout"
                },

                new ClusterMetadataEntity {
                    Id = Guid.NewGuid(),
                    ClusterId = clusterId,
                    Key = "environment",
                    Value = "development"
                },
            ],
            Destinations =
            [
                CreateDestination(
                    clusterId,
                    name: "orders-a",
                    address: "https://orders-a.example.com/",
                    health: "https://orders-a.example.com/health",
                    host: "orders.internal",
                    metadata: [("weight", "2")]
                ),
                CreateDestination(
                    clusterId,
                    name: "orders-b",
                    address: "https://orders-b.example.com/",
                    metadata: [("weight", "1")]
                ),
            ],
        };
    }

    private static ClusterEntity CreatePaymentsCluster()
    {
        var clusterId = Guid.NewGuid();

        return new ClusterEntity
        {
            Id = clusterId,
            ClusterId = "payments-cluster",
            LoadBalancingPolicy = "PowerOfTwoChoices",
            Metadata =
            [
                new ClusterMetadataEntity {
                    Id = Guid.NewGuid(),
                    ClusterId = clusterId,
                    Key = "team",
                    Value = "payments"
                },
            ],
            Destinations =
            [
                CreateDestination(
                    clusterId,
                    name: "payments-a",
                    address: "https://payments.example.com/",
                    health: "https://payments.example.com/health"
                ),
            ],
        };
    }

    private static RouteEntity CreateOrdersRoute(Guid clusterId)
    {
        var routeId = Guid.NewGuid();
        var matchId = Guid.NewGuid();

        return new RouteEntity
        {
            Id = routeId,
            RouteId = "orders-api",
            Order = 1,
            ClusterId = clusterId,
            AuthorizationPolicy = "Default",
            Timeout = TimeSpan.FromSeconds(30),
            Metadata =
            [
                new RouteMetadataEntity {
                    Id = Guid.NewGuid(),
                    RouteId = routeId,
                    Key = "team",
                    Value = "checkout"
                },
            ],
            Transforms =
            [
                new RouteTransformEntity
                {
                    Id = Guid.NewGuid(),
                    RouteId = routeId,
                    Position = 0,
                    Key = "PathRemovePrefix",
                    Value = "/api/orders",
                },
            ],
            Match = new RouteMatchEntity
            {
                Id = matchId,
                RouteId = routeId,
                Methods = ["GET", "POST"],
                Path = "/api/orders/{**catch-all}",
                Hosts =
                [
                    new RouteHostEntity {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Host = "orders.example.com"
                    },
                    new RouteHostEntity {
                        Id = Guid.NewGuid(),
                        RouteMatchId =
                        matchId,
                        Host = "*.orders.example.com"
                    },
                ],
                Headers =
                [
                    new RouteHeaderEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "X-Tenant",
                        Values = ["checkout"],
                        Mode = HeaderMatchMode.HeaderPrefix,
                    },
                ],
                QueryParameters =
                [
                    new RouteQueryParameterEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "version",
                        Values = ["v1", "v2"],
                        Mode = QueryParameterMatchMode.Exact,
                    },
                ],
            },
        };
    }

    private static RouteEntity CreatePaymentsRoute(Guid clusterId)
    {
        var routeId = Guid.NewGuid();
        var matchId = Guid.NewGuid();

        return new RouteEntity
        {
            Id = routeId,
            RouteId = "payments-api",
            Order = 2,
            ClusterId = clusterId,
            Metadata =
            [
                new RouteMetadataEntity {
                    Id = Guid.NewGuid(),
                    RouteId = routeId,
                    Key = "team",
                    Value = "payments"
                },
            ],
            Transforms =
            [
                new RouteTransformEntity
                {
                    Id = Guid.NewGuid(),
                    RouteId = routeId,
                    Position = 0,
                    Key = "PathRemovePrefix",
                    Value = "/api/payments",
                },
            ],
            Match = new RouteMatchEntity
            {
                Id = matchId,
                RouteId = routeId,
                Methods = ["GET"],
                Path = "/api/payments/{**catch-all}",
                Hosts =
                [
                    new RouteHostEntity {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Host = "payments.example.com"
                    },
                ],
                Headers =
                [
                    new RouteHeaderEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "X-Api-Key",
                        Mode = HeaderMatchMode.Exists,
                    },
                ],
            },
        };
    }

    private static DestinationEntity CreateDestination(
        Guid clusterId,
        string name,
        string address,
        string? host = null,
        string? health = null,
        (string Key, string Value)[]? metadata = null
    )
    {
        var destinationId = Guid.NewGuid();

        return new DestinationEntity
        {
            Id = destinationId,
            ClusterId = clusterId,
            Name = name,
            Address = address,
            Host = host,
            Health = health,
            Metadata = [.. (metadata ?? [])
                .Select(entry => new DestinationMetadataEntity
                {
                    Id = Guid.NewGuid(),
                    DestinationId = destinationId,
                    Key = entry.Key,
                    Value = entry.Value,
                })],
        };
    }
}
