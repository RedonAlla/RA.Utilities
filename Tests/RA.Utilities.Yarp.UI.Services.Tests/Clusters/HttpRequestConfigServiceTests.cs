using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class HttpRequestConfigServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store).CreateAsync(
            "missing-cluster",
            new ForwarderRequestBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_ReturnsConflict_WhenForwarderRequestExists()
    {
        await SeedClusterWithForwarderRequestAsync();

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store).CreateAsync(
            TestData.ClusterId,
            new ForwarderRequestBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
    }

    [Fact]
    public async Task CreateAsync_PersistsForwarderRequest()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        ForwarderRequestBaseContract request = new()
        {
            ActivityTimeout = TimeSpan.FromSeconds(30),
            Version = new Version(2, 0),
            VersionPolicy = HttpVersionPolicy.RequestVersionExact,
            AllowResponseBuffering = true,
        };

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store)
            .CreateAsync(TestData.ClusterId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ForwarderRequestEntity entity = await verify.ForwarderRequests.SingleAsync();
        entity.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(30));
        entity.Version.Should().Be("2.0");
        entity.VersionPolicy.Should().Be(HttpVersionPolicy.RequestVersionExact);
        entity.AllowResponseBuffering.Should().BeTrue();
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenForwarderRequestIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsForwarderRequestConfiguration()
    {
        await SeedClusterWithForwarderRequestAsync();

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Version.Should().Be(new Version(2, 0));
        result.Value.AllowResponseBuffering.Should().BeTrue();
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenForwarderRequestIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HttpRequestConfigService(Store).ReplaceAsync(
            TestData.ClusterId,
            new ForwarderRequestBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_PersistsForwarderRequestWithoutVersion()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store)
            .CreateAsync(
                TestData.ClusterId,
                new ForwarderRequestBaseContract { ActivityTimeout = TimeSpan.FromSeconds(45) },
                CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ForwarderRequestEntity entity = await verify.ForwarderRequests.SingleAsync();
        entity.Version.Should().BeNull();
        entity.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(45));
    }

    [Fact]
    public async Task GetAsync_ReturnsNullVersion_WhenStoredVersionIsInvalid()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HttpRequest = new ForwarderRequestEntity
        {
            ClusterId = cluster.Id,
            Version = "not-a-version",
        };

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<ForwarderRequestBaseContract> result = await new HttpRequestConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Version.Should().BeNull();
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesForwarderRequest()
    {
        await SeedClusterWithForwarderRequestAsync();

        Result result = await new HttpRequestConfigService(Store).ReplaceAsync(
            TestData.ClusterId,
            new ForwarderRequestBaseContract
            {
                ActivityTimeout = TimeSpan.FromSeconds(15),
                Version = new Version(3, 0),
                VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
                AllowResponseBuffering = false,
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ForwarderRequestEntity entity = await verify.ForwarderRequests.SingleAsync();
        entity.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(15));
        entity.Version.Should().Be("3.0");
        entity.VersionPolicy.Should().Be(HttpVersionPolicy.RequestVersionOrHigher);
        entity.AllowResponseBuffering.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_WhenForwarderRequestIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HttpRequestConfigService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_RemovesForwarderRequest()
    {
        await SeedClusterWithForwarderRequestAsync();

        Result result = await new HttpRequestConfigService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.ForwarderRequests.CountAsync()).Should().Be(0);
    }

    private async Task SeedClusterWithForwarderRequestAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HttpRequest = new ForwarderRequestEntity
        {
            ClusterId = cluster.Id,
            Version = "2.0",
            AllowResponseBuffering = true,
        };

        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
