using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class SessionAffinityServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store).CreateAsync(
            "missing-cluster",
            new SessionAffinityBaseContract { AffinityKeyName = "affinity" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_ReturnsConflict_WhenAffinityExists()
    {
        await SeedClusterWithAffinityAsync();

        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store).CreateAsync(
            TestData.ClusterId,
            new SessionAffinityBaseContract { AffinityKeyName = "other" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
        result.Error.Message.Should().Contain(TestData.ClusterId);
    }

    [Fact]
    public async Task CreateAsync_PersistsAffinityAndCookie()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        SessionAffinityBaseContract request = new()
        {
            Enabled = true,
            Policy = "Cookie",
            AffinityKeyName = "affinity",
            Cookie = new SessionAffinityCookieBaseContract
            {
                Path = "/",
                HttpOnly = true,
                SecurePolicy = CookieSecurePolicy.Always,
                SameSite = SameSiteMode.Lax,
                MaxAge = System.TimeSpan.FromMinutes(10),
            },
        };

        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store)
            .CreateAsync(TestData.ClusterId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        SessionAffinityEntity affinity = await verify.SessionAffinity
            .Include(entity => entity.Cookie)
            .SingleAsync();

        affinity.Enabled.Should().BeTrue();
        affinity.AffinityKeyName.Should().Be("affinity");
        affinity.Cookie.Should().NotBeNull();
        affinity.Cookie.Path.Should().Be("/");
        affinity.Cookie.SecurePolicy.Should().Be(CookieSecurePolicy.Always);
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenAffinityIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsAffinity()
    {
        await SeedClusterWithAffinityAsync();

        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Enabled.Should().BeTrue();
        result.Value.Cookie.Should().NotBeNull();
        result.Value.Cookie.Domain.Should().Be("example.com");
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenAffinityIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new SessionAffinityService(Store).ReplaceAsync(
            TestData.ClusterId,
            new SessionAffinityBaseContract { AffinityKeyName = "affinity" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesCookie()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.SessionAffinity = new SessionAffinityEntity
        {
            ClusterId = cluster.Id,
            Enabled = false,
            AffinityKeyName = "affinity",
        };
        await SeedAsync(context => context.Clusters.Add(cluster));

        Result result = await new SessionAffinityService(Store).ReplaceAsync(
            TestData.ClusterId,
            new SessionAffinityBaseContract
            {
                Enabled = true,
                Policy = "Cookie",
                AffinityKeyName = "affinity",
                Cookie = new SessionAffinityCookieBaseContract { Domain = "example.com" },
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        SessionAffinityEntity affinity = await verify.SessionAffinity
            .Include(entity => entity.Cookie)
            .SingleAsync();
        affinity.Enabled.Should().BeTrue();
        affinity.Cookie.Should().NotBeNull();
        affinity.Cookie.Domain.Should().Be("example.com");
    }

    [Fact]
    public async Task CreateThenGetAsync_HandlesAffinityWithoutCookie()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        await new SessionAffinityService(Store).CreateAsync(
            TestData.ClusterId,
            new SessionAffinityBaseContract
            {
                Enabled = true,
                Policy = "Header",
                AffinityKeyName = "x-affinity",
                Cookie = null,
            },
            CancellationToken.None);

        Result<SessionAffinityBaseContract> result = await new SessionAffinityService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Enabled.Should().BeTrue();
        result.Value.Policy.Should().Be("Header");
        result.Value.AffinityKeyName.Should().Be("x-affinity");
        result.Value.Cookie.Should().BeNull();
    }

    [Fact]
    public async Task ReplaceAsync_RemovesCookie_WhenOmitted()
    {
        await SeedClusterWithAffinityAsync();

        Result result = await new SessionAffinityService(Store).ReplaceAsync(
            TestData.ClusterId,
            new SessionAffinityBaseContract
            {
                Enabled = true,
                AffinityKeyName = "affinity",
                Cookie = null,
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        SessionAffinityEntity affinity = await verify.SessionAffinity
            .Include(entity => entity.Cookie)
            .SingleAsync();

        affinity.Cookie.Should().BeNull();
        (await verify.Set<SessionAffinityCookieEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_WhenAffinityIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new SessionAffinityService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAffinityAndCookie()
    {
        await SeedClusterWithAffinityAsync();

        Result deleted = await new SessionAffinityService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.SessionAffinity.CountAsync()).Should().Be(0);
        (await verify.Set<SessionAffinityCookieEntity>().CountAsync()).Should().Be(0);
    }

    private async Task SeedClusterWithAffinityAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.SessionAffinity = new SessionAffinityEntity
        {
            ClusterId = cluster.Id,
            Enabled = true,
            Policy = "Cookie",
            AffinityKeyName = "affinity",
            Cookie = new SessionAffinityCookieEntity
            {
                Domain = "example.com",
            },
        };

        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
