using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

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
}
