using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Configuration;
using EntityHeaderMode = RA.Utilities.Yarp.Entities.Enums.HeaderMatchMode;
using EntityQueryMode = RA.Utilities.Yarp.Entities.Enums.QueryParameterMatchMode;

namespace RA.Utilities.Yarp.Persistence.Tests;

/// <summary>
/// Tests for <see cref="DataStoreProxyConfigProvider"/>.
/// </summary>
public sealed class DataStoreProxyConfigProviderTests
{
    /// <summary>
    /// Verifies that persisted routes and clusters are materialized into YARP configuration.
    /// </summary>
    [Fact]
    public void GetConfig_ShouldMapPersistedConfiguration()
    {
        using var fixture = SqliteDataStoreFixture.Create();
        var clusterId = Guid.NewGuid();
        fixture.Execute(context =>
        {
            context.Clusters.Add(CreateCluster(clusterId, "orders-cluster"));
            context.Routes.Add(CreateRoute(clusterId));
        });

        var provider = new DataStoreProxyConfigProvider(fixture.ScopeFactory);

        IProxyConfig config = provider.GetConfig();

        config.Clusters.Should().ContainSingle();
        ClusterConfig clusterConfig = config.Clusters[0];
        clusterConfig.ClusterId.Should().Be("orders-cluster");
        clusterConfig.LoadBalancingPolicy.Should().Be("RoundRobin");
        clusterConfig.Metadata.Should().NotBeNull();
        clusterConfig.Metadata["team"].Should().Be("checkout");

        IReadOnlyDictionary<string, DestinationConfig> destinations = clusterConfig.Destinations;
        destinations.Should().ContainSingle();
        DestinationConfig destination = destinations.Values.Single();
        destination.Address.Should().Be("https://orders-a.example.com/");
        destination.Host.Should().Be("orders.internal");
        destination.Health.Should().Be("https://orders-a.example.com/health");
        destination.Metadata!["weight"].Should().Be("2");

        config.Routes.Should().ContainSingle();
        RouteConfig routeConfig = config.Routes[0];
        routeConfig.RouteId.Should().Be("orders-api");
        routeConfig.ClusterId.Should().Be("orders-cluster");
        routeConfig.Order.Should().Be(1);
        routeConfig.Metadata.Should().NotBeNull();
        routeConfig.Metadata["team"].Should().Be("checkout");

        RouteMatch match = routeConfig.Match;
        match.Path.Should().Be("/api/orders/{**catch-all}");
        match.Methods.Should().BeEquivalentTo("GET", "POST");
        match.Hosts.Should().BeEquivalentTo("orders.example.com");
        match.Headers.Should().ContainSingle().Subject.Name.Should().Be("X-Tenant");
        match.QueryParameters.Should().ContainSingle().Subject.Name.Should().Be("version");

        IReadOnlyList<IReadOnlyDictionary<string, string>> transforms = routeConfig.Transforms;
        transforms.Should().ContainSingle();
        transforms[0]["PathRemovePrefix"].Should().Be("/api/orders");
    }

    /// <summary>
    /// Verifies that an empty data store produces empty configuration collections.
    /// </summary>
    [Fact]
    public void GetConfig_ShouldReturnEmptyCollections_WhenDataStoreIsEmpty()
    {
        using var fixture = SqliteDataStoreFixture.Create();
        var provider = new DataStoreProxyConfigProvider(fixture.ScopeFactory);

        IProxyConfig config = provider.GetConfig();

        config.Routes.Should().BeEmpty();
        config.Clusters.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that reloading picks up new data and signals the previous configuration as changed.
    /// </summary>
    [Fact]
    public void Reload_ShouldReplaceConfigurationAndSignalChange()
    {
        using var fixture = SqliteDataStoreFixture.Create();
        fixture.Execute(context => context.Clusters.Add(CreateCluster(Guid.NewGuid(), "first-cluster")));

        var provider = new DataStoreProxyConfigProvider(fixture.ScopeFactory);
        IProxyConfig firstConfig = provider.GetConfig();
        IChangeToken firstToken = firstConfig.ChangeToken;
        firstToken.HasChanged.Should().BeFalse();

        fixture.Execute(context => context.Clusters.Add(CreateCluster(Guid.NewGuid(), "second-cluster")));

        provider.Reload();

        IProxyConfig secondConfig = provider.GetConfig();
        secondConfig.Should().NotBeSameAs(firstConfig);
        secondConfig.Clusters.Should().HaveCount(2);
        firstToken.HasChanged.Should().BeTrue();
        secondConfig.ChangeToken.HasChanged.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that the singleton provider resolves the scoped store when scope validation is enabled.
    /// </summary>
    [Fact]
    public void GetConfig_ShouldResolveScopedStore_WhenScopeValidationIsEnabled()
    {
        using var fixture = SqliteDataStoreFixture.Create();
        fixture.Execute(context => context.Clusters.Add(CreateCluster(Guid.NewGuid(), "scoped-cluster")));

        using ServiceProvider provider = fixture.BuildValidatingProvider();

        IProxyConfigProvider configProvider = provider.GetRequiredService<IProxyConfigProvider>();
        IProxyConfig config = configProvider.GetConfig();

        config.Clusters.Should().ContainSingle().Which.ClusterId.Should().Be("scoped-cluster");
    }

    private static ClusterEntity CreateCluster(Guid clusterId, string clusterName)
    {
        var destinationId = Guid.NewGuid();

        return new ClusterEntity
        {
            Id = clusterId,
            ClusterId = clusterName,
            LoadBalancingPolicy = "RoundRobin",
            Metadata =
            [
                new ClusterMetadataEntity { Id = Guid.NewGuid(), ClusterId = clusterId, Key = "team", Value = "checkout" },
            ],
            Destinations =
            [
                new DestinationEntity
                {
                    Id = destinationId,
                    ClusterId = clusterId,
                    Name = "orders-a",
                    Address = "https://orders-a.example.com/",
                    Host = "orders.internal",
                    Health = "https://orders-a.example.com/health",
                    Metadata =
                    [
                        new DestinationMetadataEntity { Id = Guid.NewGuid(), DestinationId = destinationId, Key = "weight", Value = "2" },
                    ],
                },
            ],
        };
    }

    private static RouteEntity CreateRoute(Guid clusterId)
    {
        var routeId = Guid.NewGuid();
        var matchId = Guid.NewGuid();

        return new RouteEntity
        {
            Id = routeId,
            RouteId = "orders-api",
            Order = 1,
            ClusterId = clusterId,
            Metadata =
            [
                new RouteMetadataEntity { Id = Guid.NewGuid(), RouteId = routeId, Key = "team", Value = "checkout" },
            ],
            Transforms =
            [
                new RouteTransformEntity { Id = Guid.NewGuid(), RouteId = routeId, Position = 0, Key = "PathRemovePrefix", Value = "/api/orders" },
            ],
            Match = new RouteMatchEntity
            {
                Id = matchId,
                RouteId = routeId,
                Methods = ["GET", "POST"],
                Path = "/api/orders/{**catch-all}",
                Hosts =
                [
                    new RouteHostEntity { Id = Guid.NewGuid(), RouteMatchId = matchId, Host = "orders.example.com" },
                ],
                Headers =
                [
                    new RouteHeaderEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "X-Tenant",
                        Values = ["checkout"],
                        Mode = EntityHeaderMode.HeaderPrefix,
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
                        Mode = EntityQueryMode.Exact,
                    },
                ],
            },
        };
    }

    private sealed class TestYarpDataStore(DbContextOptions<TestYarpDataStore> options) : DbContext(options), IYarpDataStore
    {
        public DbSet<ClusterEntity> Clusters => Set<ClusterEntity>();

        public DbSet<ClusterMetadataEntity> ClusterMetadata => Set<ClusterMetadataEntity>();

        public DbSet<DestinationEntity> Destinations => Set<DestinationEntity>();

        public DbSet<DestinationMetadataEntity> DestinationMetadata => Set<DestinationMetadataEntity>();

        public DbSet<RouteEntity> Routes => Set<RouteEntity>();

        public DbSet<RouteMetadataEntity> RouteMetadata => Set<RouteMetadataEntity>();

        public DbSet<RouteTransformEntity> RouteTransforms => Set<RouteTransformEntity>();

        public DbSet<HealthCheckEntity> HealthChecks => Set<HealthCheckEntity>();

        public DbSet<HttpClientEntity> HttpClients => Set<HttpClientEntity>();

        public DbSet<SessionAffinityEntity> SessionAffinity => Set<SessionAffinityEntity>();

        public DbSet<ActiveHealthCheckEntity> ActiveHealthChecks => Set<ActiveHealthCheckEntity>();

        public DbSet<ForwarderRequestEntity> ForwarderRequests => Set<ForwarderRequestEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IYarpDataStore).Assembly);
        }
    }

    private sealed class SqliteDataStoreFixture : IDisposable
    {
        private readonly SqliteConnection connection;

        private readonly ServiceCollection services;

        private readonly ServiceProvider provider;

        private SqliteDataStoreFixture(SqliteConnection connection)
        {
            this.connection = connection;

            services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<TestYarpDataStore>(options => options.UseSqlite(connection));
            services.AddScoped<IYarpDataStore>(scopeProvider => scopeProvider.GetRequiredService<TestYarpDataStore>());
            services.AddSingleton<IProxyConfigProvider, DataStoreProxyConfigProvider>();

            provider = services.BuildServiceProvider();
            ScopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

            Execute(context => context.Database.EnsureCreated());
        }

        public IServiceScopeFactory ScopeFactory { get; }

        public static SqliteDataStoreFixture Create()
        {
            SqliteConnection connection = new("Data Source=:memory:");
            connection.Open();

            return new SqliteDataStoreFixture(connection);
        }

        public ServiceProvider BuildValidatingProvider() =>
            services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

        public void Execute(Action<TestYarpDataStore> action)
        {
            using IServiceScope scope = provider.CreateScope();
            TestYarpDataStore context = scope.ServiceProvider.GetRequiredService<TestYarpDataStore>();

            action(context);
            context.SaveChanges();
        }

        public void Dispose()
        {
            provider.Dispose();
            connection.Dispose();
        }
    }
}
