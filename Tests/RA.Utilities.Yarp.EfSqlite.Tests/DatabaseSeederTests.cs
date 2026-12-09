using System;
using System.Linq;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.EfSqlite.Tests;

/// <summary>
/// Tests for <see cref="DatabaseSeeder"/>.
/// </summary>
public sealed class DatabaseSeederTests
{
    /// <summary>
    /// Verifies that the seeder creates the sample orders and payments configuration.
    /// </summary>
    [Fact]
    public void Seed_ShouldPopulateClustersRoutesAndPolicies()
    {
        using var fixture = ContextFixture.Create();
        fixture.Context.Database.EnsureCreated();

        DatabaseSeeder.Seed(fixture.Context);

        var clusters = fixture.Context.Clusters
            .AsNoTracking()
            .Include(cluster => cluster.Metadata)
            .Include(cluster => cluster.Destinations)
            .ThenInclude(destination => destination.Metadata)
            .ToList();

        clusters.Should().HaveCount(2);

        ClusterEntity orders = clusters.Should().ContainSingle(cluster => cluster.ClusterId == "orders-cluster").Which;
        orders.LoadBalancingPolicy.Should().Be("RoundRobin");
        orders.Metadata.Should().ContainEquivalentOf(new { Key = "team", Value = "checkout" });
        orders.Destinations.Should().HaveCount(2);

        DestinationEntity ordersA = orders.Destinations.Should().ContainSingle(destination => destination.Name == "orders-a").Which;
        ordersA.Address.Should().Be("https://orders-a.example.com/");
        ordersA.Host.Should().Be("orders.internal");
        ordersA.Health.Should().Be("https://orders-a.example.com/health");
        ordersA.Metadata.Should().ContainSingle(metadata => metadata.Key == "weight" && metadata.Value == "2");

        DestinationEntity ordersB = orders.Destinations.Should().ContainSingle(destination => destination.Name == "orders-b").Which;
        ordersB.Host.Should().BeNull();
        ordersB.Health.Should().BeNull();
        ordersB.Metadata.Should().ContainSingle(metadata => metadata.Key == "weight" && metadata.Value == "1");

        ClusterEntity payments = clusters.Should().ContainSingle(cluster => cluster.ClusterId == "payments-cluster").Which;
        payments.LoadBalancingPolicy.Should().Be("PowerOfTwoChoices");
        payments.Metadata.Should().ContainSingle(metadata => metadata.Key == "team" && metadata.Value == "payments");
        payments.Destinations.Should().ContainSingle(destination => destination.Name == "payments-a");

        var routes = fixture.Context.Routes
            .AsNoTracking()
            .Include(route => route.Metadata)
            .Include(route => route.Transforms)
            .Include(route => route.Match)
            .ThenInclude(match => match.Hosts)
            .Include(route => route.Match)
            .ThenInclude(match => match.Headers)
            .Include(route => route.Match)
            .ThenInclude(match => match.QueryParameters)
            .ToList();

        routes.Should().HaveCount(2);

        RouteEntity ordersRoute = routes.Should().ContainSingle(route => route.RouteId == "orders-api").Which;
        ordersRoute.Order.Should().Be(1);
        ordersRoute.ClusterId.Should().Be(orders.Id);
        ordersRoute.AuthorizationPolicy.Should().Be("Default");
        ordersRoute.Timeout.Should().Be(TimeSpan.FromSeconds(30));
        ordersRoute.Metadata.Should().ContainSingle(metadata => metadata.Key == "team" && metadata.Value == "checkout");
        ordersRoute.Transforms.Should().ContainSingle(transform =>
            transform.Position == 0 && transform.Key == "PathRemovePrefix" && transform.Value == "/api/orders");
        ordersRoute.Match.Methods.Should().BeEquivalentTo("GET", "POST");
        ordersRoute.Match.Path.Should().Be("/api/orders/{**catch-all}");
        ordersRoute.Match.Hosts.Should().HaveCount(2);
        ordersRoute.Match.Hosts.Should().ContainSingle(host => host.Host == "*.orders.example.com");
        ordersRoute.Match.Headers.Should().ContainSingle(header =>
            header.Name == "X-Tenant" && header.Mode == HeaderMatchMode.HeaderPrefix);
        RouteQueryParameterEntity version = ordersRoute.Match.QueryParameters
            .Should().ContainSingle(parameter => parameter.Name == "version").Which;
        version.Mode.Should().Be(QueryParameterMatchMode.Exact);
        version.Values.Should().BeEquivalentTo("v1", "v2");

        RouteEntity paymentsRoute = routes.Should().ContainSingle(route => route.RouteId == "payments-api").Which;
        paymentsRoute.Order.Should().Be(2);
        paymentsRoute.ClusterId.Should().Be(payments.Id);
        paymentsRoute.Transforms.Should().ContainSingle(transform => transform.Value == "/api/payments");
        paymentsRoute.Match.Methods.Should().BeEquivalentTo("GET");
        RouteHeaderEntity apiKey = paymentsRoute.Match.Headers.Should().ContainSingle().Which;
        apiKey.Name.Should().Be("X-Api-Key");
        apiKey.Mode.Should().Be(HeaderMatchMode.Exists);
        apiKey.Values.Should().BeNullOrEmpty();
    }

    /// <summary>
    /// Verifies that seeding a populated database leaves the existing data untouched.
    /// </summary>
    [Fact]
    public void Seed_ShouldSkip_WhenDatabaseAlreadyHasClusters()
    {
        using var fixture = ContextFixture.Create();
        fixture.Context.Database.EnsureCreated();
        DatabaseSeeder.Seed(fixture.Context);

        DatabaseSeeder.Seed(fixture.Context);

        fixture.Context.Clusters.Count().Should().Be(2);
        fixture.Context.Routes.Count().Should().Be(2);
    }

    /// <summary>
    /// Verifies that seeding is skipped when only routes exist, without adding clusters.
    /// </summary>
    [Fact]
    public void Seed_ShouldSkip_WhenDatabaseHasRoutesButNoClusters()
    {
        using var fixture = ContextFixture.Create();
        fixture.Context.Database.EnsureCreated();

        var routeId = Guid.NewGuid();
        fixture.Context.Routes.Add(new RouteEntity
        {
            Id = routeId,
            RouteId = "existing-route",
            Match = new RouteMatchEntity
            {
                Id = Guid.NewGuid(),
                RouteId = routeId,
            },
        });
        fixture.Context.SaveChanges();

        DatabaseSeeder.Seed(fixture.Context);

        fixture.Context.Clusters.Should().BeEmpty();
        fixture.Context.Routes.Should().ContainSingle(route => route.RouteId == "existing-route");
    }

    /// <summary>
    /// Creates an in-memory SQLite context that lives as long as the fixture.
    /// </summary>
    private sealed class ContextFixture : IDisposable
    {
        private readonly SqliteConnection connection;

        private ContextFixture(SqliteConnection connection)
        {
            this.connection = connection;

            DbContextOptions<YarpSqliteDbContext> options = new DbContextOptionsBuilder<YarpSqliteDbContext>()
                .UseSqlite(connection)
                .Options;

            Context = new YarpSqliteDbContext(options);
        }

        /// <summary>
        /// Gets the context under test.
        /// </summary>
        public YarpSqliteDbContext Context { get; }

        /// <summary>
        /// Creates a fixture backed by an open in-memory SQLite connection.
        /// </summary>
        /// <returns>The fixture.</returns>
        public static ContextFixture Create()
        {
            SqliteConnection connection = new("Data Source=:memory:");
            connection.Open();

            return new ContextFixture(connection);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Context.Dispose();
            connection.Dispose();
        }
    }
}
