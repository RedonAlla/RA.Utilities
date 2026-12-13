using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class HealthCheckServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<HealthCheckBaseContract> result = await new HealthCheckService(Store).CreateAsync(
            "missing-cluster",
            new HealthCheckBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_ReturnsConflict_WhenHealthCheckExists()
    {
        await SeedClusterWithHealthCheckAsync();

        Result<HealthCheckBaseContract> result = await new HealthCheckService(Store).CreateAsync(
            TestData.ClusterId,
            new HealthCheckBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
    }

    [Fact]
    public async Task CreateAsync_PersistsActiveAndPassiveChecks()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        HealthCheckBaseContract request = new()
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
                Path = "/health",
                Query = "?probe=1",
            },
        };

        Result<HealthCheckBaseContract> result = await new HealthCheckService(Store)
            .CreateAsync(TestData.ClusterId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        HealthCheckEntity healthCheck = await verify.HealthChecks
            .Include(entity => entity.Active)
            .Include(entity => entity.Passive)
            .SingleAsync();

        healthCheck.AvailableDestinationsPolicy.Should().Be(HealthCheckConstants.AvailableDestinations.HealthyAndUnknown);
        healthCheck.Passive.Should().NotBeNull();
        healthCheck.Passive.ReactivationPeriod.Should().Be(TimeSpan.FromMinutes(5));
        healthCheck.Active.Should().NotBeNull();
        healthCheck.Active.Path.Should().Be("/health");
        healthCheck.Active.Query.Should().Be("?probe=1");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenHealthCheckIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<HealthCheckBaseContract> result = await new HealthCheckService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_AppliesDefaultPolicies()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HealthCheck = new HealthCheckEntity
        {
            ClusterId = cluster.Id,
            Active = new ActiveHealthCheckEntity
            {
                Enabled = true,
                Policy = null,
            },
        };

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<HealthCheckBaseContract> result = await new HealthCheckService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.AvailableDestinationsPolicy.Should().Be(HealthCheckConstants.AvailableDestinations.HealthyOrPanic);
        result.Value.Active.Should().NotBeNull();
        result.Value.Active.Policy.Should().Be(HealthCheckConstants.ActivePolicy.ConsecutiveFailures);
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenHealthCheckIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HealthCheckService(Store).ReplaceAsync(
            TestData.ClusterId,
            new HealthCheckBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesChecksAndRemovesPassiveConfiguration()
    {
        await SeedClusterWithHealthCheckAsync();

        Result result = await new HealthCheckService(Store).ReplaceAsync(
            TestData.ClusterId,
            new HealthCheckBaseContract
            {
                AvailableDestinationsPolicy = HealthCheckConstants.AvailableDestinations.HealthyOrPanic,
                Active = new ActiveHealthCheckBaseContract
                {
                    Enabled = false,
                    Path = "/ready",
                },
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        HealthCheckEntity healthCheck = await verify.HealthChecks
            .Include(entity => entity.Active)
            .Include(entity => entity.Passive)
            .SingleAsync();

        healthCheck.Passive.Should().BeNull();
        healthCheck.Active.Should().NotBeNull();
        healthCheck.Active.Path.Should().Be("/ready");
        (await verify.Set<PassiveHealthCheckEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_WhenHealthCheckIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HealthCheckService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_RemovesHealthCheckGraph()
    {
        await SeedClusterWithHealthCheckAsync();

        Result result = await new HealthCheckService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.HealthChecks.CountAsync()).Should().Be(0);
        (await verify.Set<ActiveHealthCheckEntity>().CountAsync()).Should().Be(0);
    }

    private async Task SeedClusterWithHealthCheckAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HealthCheck = new HealthCheckEntity
        {
            ClusterId = cluster.Id,
            AvailableDestinationsPolicy = HealthCheckConstants.AvailableDestinations.HealthyOrPanic,
            Passive = new PassiveHealthCheckEntity
            {
                Enabled = true,
                Policy = "TransportFailureRate",
            },
            Active = new ActiveHealthCheckEntity
            {
                Enabled = true,
                Path = "/health",
            },
        };

        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
