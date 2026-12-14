using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class DestinationServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<string> result = await new DestinationService(Store).CreateAsync(
            "missing-cluster",
            new DestinationBaseContract { Name = "orders-a", Address = "https://orders-a.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateName()
    {
        await SeedClusterWithDestinationAsync("orders-a");

        Result<string> result = await new DestinationService(Store).CreateAsync(
            TestData.ClusterId,
            new DestinationBaseContract { Name = "orders-a", Address = "https://other.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(DestinationBaseContract.Name));
    }

    [Fact]
    public async Task CreateAsync_PersistsDestination()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<string> result = await new DestinationService(Store).CreateAsync(
            TestData.ClusterId,
            new DestinationBaseContract
            {
                Name = "orders-b",
                Address = "https://orders-b.internal/",
                Metadata = TestData.Metadata(("region", "eu")),
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Be("orders-b");

        using TestYarpDataStore verify = CreateVerificationContext();
        DestinationEntity destination = await verify.Destinations
            .Include(entity => entity.Metadata)
            .SingleAsync();
        destination.Name.Should().Be("orders-b");
        destination.Metadata.Should().ContainSingle(entry => entry.Key == "region" && entry.Value == "eu");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_ThenReturnsMappedDestination()
    {
        await SeedClusterWithDestinationAsync("orders-a");

        DestinationService service = new(Store);

        Result<DestinationBaseContract> missing = await service
            .GetAsync(TestData.ClusterId, "missing", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<DestinationBaseContract> result = await service
            .GetAsync(TestData.ClusterId, "orders-a", CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Name.Should().Be("orders-a");
        result.Value.Address.Should().Be("https://orders-a.internal/");
    }

    [Fact]
    public async Task GetAsync_ReturnsFirstMatch_WhenStoredDuplicatesExist()
    {
        ClusterEntity cluster = TestData.NewCluster();
        DestinationEntity first = TestData.NewDestination("orders-a", cluster.Id);
        DestinationEntity duplicate = TestData.NewDestination("orders-a", cluster.Id);
        cluster.Destinations.Add(first);
        cluster.Destinations.Add(duplicate);

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result<DestinationBaseContract> result = await new DestinationService(Store)
            .GetAsync(TestData.ClusterId, "orders-a", CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Name.Should().Be("orders-a");
        result.Value.Address.Should().BeOneOf(first.Address, duplicate.Address);
    }

    [Fact]
    public async Task ReplaceAsync_RejectsNameMismatch()
    {
        await SeedClusterWithDestinationAsync("orders-a");

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract { Name = "orders-b", Address = "https://orders-b.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(DestinationBaseContract.Name));
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenDestinationIsMissing()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract { Name = "orders-a", Address = "https://orders-a.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesDestinationAndMetadata()
    {
        await SeedClusterWithDestinationAsync("orders-a", ("old", "value"));

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract
            {
                Name = "orders-a",
                Address = "https://new-orders-a.internal/",
                Health = "https://new-orders-a.internal/health",
                Host = "orders.internal",
                Metadata = TestData.Metadata(("region", "eu")),
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        DestinationEntity destination = await verify.Destinations
            .Include(entity => entity.Metadata)
            .SingleAsync();

        destination.Address.Should().Be("https://new-orders-a.internal/");
        destination.Health.Should().Be("https://new-orders-a.internal/health");
        destination.Host.Should().Be("orders.internal");
        destination.Metadata.Should().ContainSingle(entry => entry.Key == "region" && entry.Value == "eu");
    }

    [Fact]
    public async Task ReplaceAsync_UpdatesExistingMetadataAndAddsNewEntry()
    {
        await SeedClusterWithDestinationAsync("orders-a", ("region", "us"), ("stale", "yes"));

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract
            {
                Name = "orders-a",
                Address = "https://orders-a.internal/",
                Metadata = TestData.Metadata(("region", "eu"), ("tier", "gold")),
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        DestinationEntity destination = await verify.Destinations
            .Include(entity => entity.Metadata)
            .SingleAsync();

        destination.Metadata.Should().HaveCount(2);
        destination.Metadata.Should().Contain(entry => entry.Key == "region" && entry.Value == "eu");
        destination.Metadata.Should().Contain(entry => entry.Key == "tier" && entry.Value == "gold");
    }

    [Fact]
    public async Task ReplaceAsync_ClearsMetadata_WhenOmitted()
    {
        await SeedClusterWithDestinationAsync("orders-a", ("region", "eu"));

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract
            {
                Name = "orders-a",
                Address = "https://orders-a.internal/",
                Metadata = null,
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        DestinationEntity destination = await verify.Destinations
            .Include(entity => entity.Metadata)
            .SingleAsync();

        destination.Metadata.Should().BeEmpty();
        (await verify.DestinationMetadata.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task ReplaceAsync_RejectsDuplicateStoredNames()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.Destinations.Add(TestData.NewDestination("orders-a", cluster.Id));
        cluster.Destinations.Add(TestData.NewDestination("orders-a", cluster.Id));

        await SeedAsync(context => context.Clusters.Add(cluster));

        Result result = await new DestinationService(Store).ReplaceAsync(
            TestData.ClusterId,
            "orders-a",
            new DestinationBaseContract { Name = "orders-a", Address = "https://changed.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(DestinationBaseContract.Name));

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Destinations.CountAsync(destination => destination.Name == "orders-a")).Should().Be(2);
        (await verify.Destinations.AnyAsync(destination => destination.Address == "https://changed.internal/"))
            .Should().BeFalse();
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result result = await new DestinationService(Store).ReplaceAsync(
            "missing-cluster",
            "orders-a",
            new DestinationBaseContract { Name = "orders-a", Address = "https://orders-a.internal/" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result result = await new DestinationService(Store)
            .DeleteAsync("missing-cluster", "orders-a", CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ThenDeletesDestination()
    {
        await SeedClusterWithDestinationAsync("orders-a");

        DestinationService service = new(Store);

        Result missing = await service.DeleteAsync(TestData.ClusterId, "missing", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.ClusterId, "orders-a", CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Destinations.CountAsync()).Should().Be(0);
    }

    private async Task SeedClusterWithDestinationAsync(string name, params (string Key, string Value)[] metadata)
    {
        ClusterEntity cluster = TestData.NewCluster();
        DestinationEntity destination = TestData.NewDestination(name, cluster.Id);

        foreach ((string key, string value) in metadata)
        {
            destination.Metadata.Add(new DestinationMetadataEntity
            {
                Key = key,
                Value = value,
            });
        }

        cluster.Destinations.Add(destination);
        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
