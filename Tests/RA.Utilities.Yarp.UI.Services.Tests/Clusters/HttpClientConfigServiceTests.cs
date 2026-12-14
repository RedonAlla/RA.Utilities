using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class HttpClientConfigServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store).CreateAsync(
            "missing-cluster",
            new HttpClientBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_ReturnsConflict_WhenHttpClientExists()
    {
        await SeedClusterWithHttpClientAsync();

        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store).CreateAsync(
            TestData.ClusterId,
            new HttpClientBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
    }

    [Fact]
    public async Task CreateAsync_PersistsHttpClientAndWebProxy()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        HttpClientBaseContract request = new()
        {
            MaxConnectionsPerServer = 12,
            DangerousAcceptAnyServerCertificate = true,
            EnableMultipleHttp2Connections = true,
            RequestHeaderEncoding = "utf-8",
            ResponseHeaderEncoding = "utf-8",
            WebProxy = new WebProxyBaseContract
            {
                Address = "http://proxy.internal:8080",
                BypassOnLocal = true,
                UseDefaultCredentials = false,
            },
        };

        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store)
            .CreateAsync(TestData.ClusterId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        HttpClientEntity client = await verify.HttpClients
            .Include(entity => entity.WebProxy)
            .SingleAsync();

        client.MaxConnectionsPerServer.Should().Be(12);
        client.EnableMultipleHttp2Connections.Should().BeTrue();
        client.WebProxy.Should().NotBeNull();
        client.WebProxy.Address.Should().Be("http://proxy.internal:8080");
        client.WebProxy.BypassOnLocal.Should().BeTrue();
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenHttpClientIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsHttpClientConfiguration()
    {
        await SeedClusterWithHttpClientAsync();

        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.MaxConnectionsPerServer.Should().Be(5);
        result.Value.WebProxy.Should().NotBeNull();
        result.Value.WebProxy.Address.Should().Be("http://proxy.internal:8080");
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenHttpClientIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HttpClientConfigService(Store).ReplaceAsync(
            TestData.ClusterId,
            new HttpClientBaseContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsConfigurationWithoutWebProxy()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HttpClient = new HttpClientEntity
        {
            ClusterId = cluster.Id,
            MaxConnectionsPerServer = 7,
            RequestHeaderEncoding = "utf-8",
            WebProxy = null,
        };

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<HttpClientBaseContract> result = await new HttpClientConfigService(Store)
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.MaxConnectionsPerServer.Should().Be(7);
        result.Value.RequestHeaderEncoding.Should().Be("utf-8");
        result.Value.WebProxy.Should().BeNull();
    }

    [Fact]
    public async Task ReplaceAsync_CreatesWebProxy_WhenAbsent()
    {
        await SeedAsync(context =>
        {
            ClusterEntity cluster = TestData.NewCluster();
            cluster.HttpClient = new HttpClientEntity { ClusterId = cluster.Id };
            context.Clusters.Add(cluster);
        });

        Result result = await new HttpClientConfigService(Store).ReplaceAsync(
            TestData.ClusterId,
            new HttpClientBaseContract
            {
                WebProxy = new WebProxyBaseContract
                {
                    Address = "http://proxy.internal:8080",
                    UseDefaultCredentials = true,
                },
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        HttpClientEntity client = await verify.HttpClients
            .Include(entity => entity.WebProxy)
            .SingleAsync();

        client.WebProxy.Should().NotBeNull();
        client.WebProxy.Address.Should().Be("http://proxy.internal:8080");
        client.WebProxy.UseDefaultCredentials.Should().BeTrue();
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesConfigurationAndRemovesWebProxy()
    {
        await SeedClusterWithHttpClientAsync();

        Result result = await new HttpClientConfigService(Store).ReplaceAsync(
            TestData.ClusterId,
            new HttpClientBaseContract
            {
                MaxConnectionsPerServer = 20,
                WebProxy = null,
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        HttpClientEntity client = await verify.HttpClients
            .Include(entity => entity.WebProxy)
            .SingleAsync();

        client.MaxConnectionsPerServer.Should().Be(20);
        client.WebProxy.Should().BeNull();
        (await verify.Set<WebProxyEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_WhenHttpClientIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new HttpClientConfigService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_RemovesHttpClientAndWebProxy()
    {
        await SeedClusterWithHttpClientAsync();

        Result result = await new HttpClientConfigService(Store)
            .DeleteAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.HttpClients.CountAsync()).Should().Be(0);
        (await verify.Set<WebProxyEntity>().CountAsync()).Should().Be(0);
    }

    private async Task SeedClusterWithHttpClientAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.HttpClient = new HttpClientEntity
        {
            ClusterId = cluster.Id,
            MaxConnectionsPerServer = 5,
            WebProxy = new WebProxyEntity
            {
                Address = "http://proxy.internal:8080",
            },
        };

        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
