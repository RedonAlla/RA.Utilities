using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class ClusterServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_PersistsAggregate()
    {
        ClusterContract contract = new()
        {
            ClusterId = TestData.ClusterId,
            LoadBalancingPolicy = "RoundRobin",
            Metadata = TestData.Metadata(("team", "checkout")),
            Destinations =
            [
                new DestinationBaseContract
                {
                    Name = "orders-a",
                    Address = "https://orders-a.internal/",
                    Metadata = TestData.Metadata(("region", "eu")),
                },
            ],
        };

        Result<string> result = await new ClusterService(Store)
            .CreateAsync(contract, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Be(TestData.ClusterId);

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity cluster = await verify.Clusters
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Destinations)
            .ThenInclude(destination => destination.Metadata)
            .SingleAsync();

        cluster.ClusterId.Should().Be(TestData.ClusterId);
        cluster.LoadBalancingPolicy.Should().Be("RoundRobin");
        cluster.Metadata.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "checkout");
        cluster.Destinations.Should().ContainSingle()
            .Which.Metadata.Should().ContainSingle(entry => entry.Key == "region" && entry.Value == "eu");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<ClusterContract> result = await new ClusterService(Store)
            .GetAsync("missing-cluster", CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsMappedCluster()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.Metadata.Add(new ClusterMetadataEntity
        {
            ClusterId = cluster.Id,
            Key = "team",
            Value = "checkout",
        });

        DestinationEntity destination = TestData.NewDestination();
        destination.Metadata.Add(new DestinationMetadataEntity
        {
            Key = "region",
            Value = "eu",
        });
        cluster.Destinations.Add(destination);

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<ClusterContract> result = await new ClusterService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.ClusterId.Should().Be(TestData.ClusterId);
        result.Value.Metadata.Should().Contain("team", "checkout");
        result.Value.Destinations.Should().ContainSingle();
        result.Value.Destinations[0].Name.Should().Be("orders-a");
        result.Value.Destinations[0].Metadata.Should().Contain("region", "eu");
    }

    [Fact]
    public async Task ListAsync_ReturnsClustersOrderedById()
    {
        ClusterEntity beta = TestData.NewCluster("beta-cluster");
        ClusterEntity alpha = TestData.NewCluster("alpha-cluster");

        await SeedAsync(context => context.Clusters.AddRange(beta, alpha));

        Result<IReadOnlyList<ClusterContract>> result = await new ClusterService(Store)
            .ListAsync(CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Select(cluster => cluster.ClusterId).Should().Equal("alpha-cluster", "beta-cluster");
    }

    [Fact]
    public async Task PatchAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result result = await new ClusterService(Store).PatchAsync(
            "missing-cluster",
            new ClusterPatchContract { ClusterId = "renamed" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task PatchAsync_ReturnsConflict_WhenRenamingToExistingCluster()
    {
        ClusterEntity first = TestData.NewCluster("first-cluster");
        ClusterEntity second = TestData.NewCluster("second-cluster");

        await SeedAsync(context => context.Clusters.AddRange(first, second));

        Result result = await new ClusterService(Store).PatchAsync(
            "first-cluster",
            new ClusterPatchContract { ClusterId = "second-cluster" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
        result.Error.Message.Should().Contain("second-cluster");
    }

    [Fact]
    public async Task PatchAsync_RenamesClusterAndAppliesDefaultPolicy()
    {
        ClusterEntity cluster = TestData.NewCluster();
        await SeedAsync(context => context.Clusters.Add(cluster));

        Result result = await new ClusterService(Store).PatchAsync(
            TestData.ClusterId,
            new ClusterPatchContract
            {
                ClusterId = "orders-v2",
                LoadBalancingPolicy = " ",
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity persisted = await verify.Clusters.SingleAsync();
        persisted.ClusterId.Should().Be("orders-v2");
        persisted.LoadBalancingPolicy.Should().Be("PowerOfTwoChoices");
    }

    [Fact]
    public async Task PatchAsync_UpdatesPolicyWithoutRename()
    {
        ClusterEntity cluster = TestData.NewCluster();
        await SeedAsync(context => context.Clusters.Add(cluster));

        Result result = await new ClusterService(Store).PatchAsync(
            TestData.ClusterId,
            new ClusterPatchContract
            {
                ClusterId = TestData.ClusterId,
                LoadBalancingPolicy = "LeastRequests",
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity persisted = await verify.Clusters.SingleAsync();
        persisted.ClusterId.Should().Be(TestData.ClusterId);
        persisted.LoadBalancingPolicy.Should().Be("LeastRequests");
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsConflict_WhenRenamingToExistingCluster()
    {
        ClusterEntity first = TestData.NewCluster("first-cluster");
        ClusterEntity second = TestData.NewCluster("second-cluster");

        await SeedAsync(context => context.Clusters.AddRange(first, second));

        Result result = await new ClusterService(Store).ReplaceAsync(
            "first-cluster",
            TestData.NewClusterContract("second-cluster"),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesAggregateAndRemovesOrphans()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.Metadata.Add(new ClusterMetadataEntity
        {
            ClusterId = cluster.Id,
            Key = "old",
            Value = "value",
        });
        cluster.Destinations.Add(TestData.NewDestination("orders-a", cluster.Id));
        cluster.Destinations.Add(TestData.NewDestination("orders-old", cluster.Id));

        await SeedAsync(context => context.Clusters.Add(cluster));

        ClusterContract replacement = new()
        {
            ClusterId = TestData.ClusterId,
            LoadBalancingPolicy = "RoundRobin",
            Metadata = TestData.Metadata(("team", "checkout")),
            Destinations =
            [
                new DestinationBaseContract
                {
                    Name = "orders-a",
                    Address = "https://new-orders-a.internal/",
                    Metadata = TestData.Metadata(("region", "eu")),
                },
                new DestinationBaseContract
                {
                    Name = "orders-b",
                    Address = "https://orders-b.internal/",
                },
            ],
        };

        Result result = await new ClusterService(Store)
            .ReplaceAsync(TestData.ClusterId, replacement, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity persisted = await verify.Clusters
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Destinations)
            .ThenInclude(destination => destination.Metadata)
            .SingleAsync();

        persisted.Metadata.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "checkout");
        persisted.Destinations.Select(destination => destination.Name)
            .Should().BeEquivalentTo("orders-a", "orders-b");

        DestinationEntity updated = persisted.Destinations.Single(destination => destination.Name == "orders-a");
        updated.Address.Should().Be("https://new-orders-a.internal/");
        updated.Metadata.Should().ContainSingle(entry => entry.Key == "region" && entry.Value == "eu");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ThenDeletesCluster()
    {
        ClusterService service = new(Store);

        Result missing = await service.DeleteAsync("missing-cluster", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result deleted = await service.DeleteAsync(TestData.ClusterId, CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Clusters.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task CreateThenGetAsync_RoundTripsNestedConfiguration()
    {
        ClusterService service = new(Store);

        Result<string> created = await service.CreateAsync(FullClusterContract(), CancellationToken.None);
        created.Succeeded.Should().BeTrue();

        Result<ClusterContract> fetched = await service.GetAsync(TestData.ClusterId, CancellationToken.None);

        fetched.Succeeded.Should().BeTrue();
        ClusterContract value = fetched.Value;
        value.Metadata.Should().Contain("team", "checkout");

        value.SessionAffinity.Should().NotBeNull();
        value.SessionAffinity.Enabled.Should().BeTrue();
        value.SessionAffinity.Policy.Should().Be("Cookie");
        value.SessionAffinity.FailurePolicy.Should().Be("Redistribute");
        value.SessionAffinity.AffinityKeyName.Should().Be("affinity");
        value.SessionAffinity.Cookie.Should().NotBeNull();
        value.SessionAffinity.Cookie.Path.Should().Be("/");
        value.SessionAffinity.Cookie.Domain.Should().Be("example.com");
        value.SessionAffinity.Cookie.SecurePolicy.Should().Be(CookieSecurePolicy.Always);
        value.SessionAffinity.Cookie.SameSite.Should().Be(SameSiteMode.Strict);
        value.SessionAffinity.Cookie.Expiration.Should().Be(TimeSpan.FromHours(1));
        value.SessionAffinity.Cookie.MaxAge.Should().Be(TimeSpan.FromMinutes(30));
        value.SessionAffinity.Cookie.IsEssential.Should().BeTrue();

        value.HealthCheck.Should().NotBeNull();
        value.HealthCheck.AvailableDestinationsPolicy.Should()
            .Be(HealthCheckConstants.AvailableDestinations.HealthyAndUnknown);
        value.HealthCheck.Passive.Should().NotBeNull();
        value.HealthCheck.Passive.Policy.Should().Be("TransportFailureRate");
        value.HealthCheck.Passive.ReactivationPeriod.Should().Be(TimeSpan.FromMinutes(5));
        value.HealthCheck.Active.Should().NotBeNull();
        value.HealthCheck.Active.Interval.Should().Be(TimeSpan.FromSeconds(10));
        value.HealthCheck.Active.Timeout.Should().Be(TimeSpan.FromSeconds(2));
        value.HealthCheck.Active.Path.Should().Be("/health");
        value.HealthCheck.Active.Query.Should().Be("?probe=1");

        value.HttpClient.Should().NotBeNull();
        value.HttpClient.SslProtocols.Should().Be(SslProtocols.None);
        value.HttpClient.DangerousAcceptAnyServerCertificate.Should().BeTrue();
        value.HttpClient.MaxConnectionsPerServer.Should().Be(12);
        value.HttpClient.RequestHeaderEncoding.Should().Be("utf-8");
        value.HttpClient.ResponseHeaderEncoding.Should().Be("utf-16");
        value.HttpClient.WebProxy.Should().NotBeNull();
        value.HttpClient.WebProxy.Address.Should().Be("http://proxy.internal:8080");
        value.HttpClient.WebProxy.BypassOnLocal.Should().BeTrue();

        value.HttpRequest.Should().NotBeNull();
        value.HttpRequest.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(30));
        value.HttpRequest.Version.Should().Be(new Version(2, 1));
        value.HttpRequest.VersionPolicy.Should().Be(HttpVersionPolicy.RequestVersionOrHigher);
        value.HttpRequest.AllowResponseBuffering.Should().BeTrue();

        value.Destinations.Should().ContainSingle();
        value.Destinations[0].Health.Should().Be("https://orders-a.internal/health");
        value.Destinations[0].Host.Should().Be("orders.internal");
        value.Destinations[0].Metadata.Should().Contain("region", "eu");
    }

    [Fact]
    public async Task GetAsync_AppliesHealthAndVersionDefaults()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HealthCheck = new HealthCheckEntity
        {
            ClusterId = cluster.Id,
            AvailableDestinationsPolicy = null,
            Active = new ActiveHealthCheckEntity
            {
                Enabled = true,
                Policy = null,
            },
        };
        cluster.HttpRequest = new ForwarderRequestEntity
        {
            ClusterId = cluster.Id,
            Version = "not-a-version",
        };

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<ClusterContract> result = await new ClusterService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.HealthCheck.Should().NotBeNull();
        result.Value.HealthCheck.AvailableDestinationsPolicy.Should()
            .Be(HealthCheckConstants.AvailableDestinations.HealthyOrPanic);
        result.Value.HealthCheck.Active.Should().NotBeNull();
        result.Value.HealthCheck.Active.Policy.Should().Be(HealthCheckConstants.ActivePolicy.ConsecutiveFailures);
        result.Value.HttpRequest.Should().NotBeNull();
        result.Value.HttpRequest.Version.Should().BeNull();
    }

    [Fact]
    public async Task ReplaceAsync_CreatesNestedConfiguration_WhenAbsent()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new ClusterService(Store)
            .ReplaceAsync(TestData.ClusterId, FullClusterContract(), CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity persisted = await verify.Clusters
            .Include(entity => entity.SessionAffinity)
            .ThenInclude(affinity => affinity!.Cookie)
            .Include(entity => entity.HealthCheck)
            .ThenInclude(healthCheck => healthCheck!.Passive)
            .Include(entity => entity.HealthCheck)
            .ThenInclude(healthCheck => healthCheck!.Active)
            .Include(entity => entity.HttpClient)
            .ThenInclude(client => client!.WebProxy)
            .Include(entity => entity.HttpRequest)
            .SingleAsync();

        persisted.SessionAffinity.Should().NotBeNull();
        persisted.SessionAffinity.Cookie.Should().NotBeNull();
        persisted.HealthCheck.Should().NotBeNull();
        persisted.HealthCheck.Passive.Should().NotBeNull();
        persisted.HealthCheck.Active.Should().NotBeNull();
        persisted.HttpClient.Should().NotBeNull();
        persisted.HttpClient.WebProxy.Should().NotBeNull();
        persisted.HttpRequest.Should().NotBeNull();
        persisted.HttpRequest.Version.Should().Be("2.1");
    }

    [Fact]
    public async Task ReplaceAsync_RemovesNestedConfiguration_WhenOmitted()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.SessionAffinity = new SessionAffinityEntity
        {
            ClusterId = cluster.Id,
            AffinityKeyName = "affinity",
            Cookie = new SessionAffinityCookieEntity { Domain = "example.com" },
        };
        cluster.HealthCheck = new HealthCheckEntity
        {
            ClusterId = cluster.Id,
            Passive = new PassiveHealthCheckEntity { Enabled = true },
            Active = new ActiveHealthCheckEntity { Enabled = true },
        };
        cluster.HttpClient = new HttpClientEntity
        {
            ClusterId = cluster.Id,
            WebProxy = new WebProxyEntity { Address = "http://proxy.internal:8080" },
        };
        cluster.HttpRequest = new ForwarderRequestEntity
        {
            ClusterId = cluster.Id,
            Version = "2.0",
        };

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result result = await new ClusterService(Store).ReplaceAsync(
            TestData.ClusterId,
            new ClusterContract { ClusterId = TestData.ClusterId, Destinations = null },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity persisted = await verify.Clusters.SingleAsync();
        persisted.SessionAffinity.Should().BeNull();
        persisted.HealthCheck.Should().BeNull();
        persisted.HttpClient.Should().BeNull();
        persisted.HttpRequest.Should().BeNull();
        (await verify.SessionAffinity.CountAsync()).Should().Be(0);
        (await verify.Set<SessionAffinityCookieEntity>().CountAsync()).Should().Be(0);
        (await verify.HealthChecks.CountAsync()).Should().Be(0);
        (await verify.Set<PassiveHealthCheckEntity>().CountAsync()).Should().Be(0);
        (await verify.Set<ActiveHealthCheckEntity>().CountAsync()).Should().Be(0);
        (await verify.HttpClients.CountAsync()).Should().Be(0);
        (await verify.Set<WebProxyEntity>().CountAsync()).Should().Be(0);
        (await verify.ForwarderRequests.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result result = await new ClusterService(Store).ReplaceAsync(
            "missing-cluster",
            TestData.NewClusterContract("missing-cluster"),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    private static ClusterContract FullClusterContract() => new()
    {
        ClusterId = TestData.ClusterId,
        LoadBalancingPolicy = "RoundRobin",
        Metadata = TestData.Metadata(("team", "checkout")),
        SessionAffinity = new SessionAffinityBaseContract
        {
            Enabled = true,
            Policy = "Cookie",
            FailurePolicy = "Redistribute",
            AffinityKeyName = "affinity",
            Cookie = new SessionAffinityCookieBaseContract
            {
                Path = "/",
                Domain = "example.com",
                HttpOnly = true,
                SecurePolicy = CookieSecurePolicy.Always,
                SameSite = SameSiteMode.Strict,
                Expiration = TimeSpan.FromHours(1),
                MaxAge = TimeSpan.FromMinutes(30),
                IsEssential = true,
            },
        },
        HealthCheck = new HealthCheckBaseContract
        {
            AvailableDestinationsPolicy = HealthCheckConstants.AvailableDestinations.HealthyAndUnknown,
            Passive = new PassiveHealthCheckBaseContract
            {
                Enabled = true,
                Policy = "TransportFailureRate",
                ReactivationPeriod = TimeSpan.FromMinutes(5),
            },
            Active = new ActiveHealthCheckBaseContract
            {
                Enabled = true,
                Interval = TimeSpan.FromSeconds(10),
                Timeout = TimeSpan.FromSeconds(2),
                Policy = HealthCheckConstants.ActivePolicy.ConsecutiveFailures,
                Path = "/health",
                Query = "?probe=1",
            },
        },
        HttpClient = new HttpClientBaseContract
        {
            SslProtocols = SslProtocols.None,
            DangerousAcceptAnyServerCertificate = true,
            MaxConnectionsPerServer = 12,
            EnableMultipleHttp2Connections = true,
            RequestHeaderEncoding = "utf-8",
            ResponseHeaderEncoding = "utf-16",
            WebProxy = new WebProxyBaseContract
            {
                Address = "http://proxy.internal:8080",
                BypassOnLocal = true,
                UseDefaultCredentials = false,
            },
        },
        HttpRequest = new ForwarderRequestBaseContract
        {
            ActivityTimeout = TimeSpan.FromSeconds(30),
            Version = new Version(2, 1),
            VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
            AllowResponseBuffering = true,
        },
        Destinations =
        [
            new DestinationBaseContract
            {
                Name = "orders-a",
                Address = "https://orders-a.internal/",
                Health = "https://orders-a.internal/health",
                Host = "orders.internal",
                Metadata = TestData.Metadata(("region", "eu")),
            },
        ],
    };
}
