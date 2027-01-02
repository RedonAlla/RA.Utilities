using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Extensions;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class ClusterMetadataServiceTests : YarpServiceTestBase
{
    private readonly IValidator<ClusterMetadataMergeContract> _metadataValidator = CreateMetadataValidator();

    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenClusterOrMetadataIsMissing()
    {
        ClusterMetadataService service = CreateService();

        Result<Dictionary<string, string>> missingCluster = await service
            .GetAsync("missing-cluster", CancellationToken.None);
        missingCluster.Error!.Kind.Should().Be(ErrorKind.NotFound);

        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result<Dictionary<string, string>> empty = await service
            .GetAsync(TestData.ClusterId, CancellationToken.None);
        empty.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsStoredMetadata()
    {
        await SeedClusterAsync(("team", "checkout"));

        Result<Dictionary<string, string>> result = await CreateService()
            .GetAsync(TestData.ClusterId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Contain("team", "checkout");
    }

    [Fact]
    public async Task MergeAsync_ReturnsNotFound_WhenClusterIsMissing()
    {
        Result<Dictionary<string, string>> result = await CreateService()
            .MergeAsync("missing-cluster", TestData.MetadataMerge(("team", "checkout")), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task MergeAsync_ReturnsValidationError_WhenKeysAreDuplicated()
    {
        await SeedClusterAsync(("team", "checkout"));

        Result<Dictionary<string, string>> result = await CreateService()
            .MergeAsync(
                TestData.ClusterId,
                TestData.MetadataMerge(("tier", "gold"), ("tier", "silver")),
                CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(ClusterMetadataMergeContract.Entries));
        result.Error.Errors[nameof(ClusterMetadataMergeContract.Entries)]
            .Should().Contain(message => message.Contains("Metadata keys must be unique"));

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.ClusterMetadata.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task MergeAsync_AddsAndUpdatesEntries()
    {
        await SeedClusterAsync(("team", "checkout"), ("tier", "old"));

        Result<Dictionary<string, string>> result = await CreateService()
            .MergeAsync(
                TestData.ClusterId,
                TestData.MetadataMerge(("tier", "new"), ("owner", "gateway")),
                CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(TestData.Metadata(("team", "checkout"), ("tier", "new"), ("owner", "gateway")));

        using TestYarpDataStore verify = CreateVerificationContext();
        List<ClusterMetadataEntity> entries = await verify.ClusterMetadata.ToListAsync();
        entries.Should().HaveCount(3);
        entries.Should().Contain(entry => entry.Key == "tier" && entry.Value == "new");
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenMetadataIsEmpty()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        Result result = await CreateService()
            .ReplaceAsync(TestData.ClusterId, TestData.Metadata(("team", "checkout")), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_ReplacesAllEntries()
    {
        await SeedClusterAsync(("team", "checkout"), ("orphan", "old"));

        Result result = await CreateService()
            .ReplaceAsync(TestData.ClusterId, TestData.Metadata(("team", "platform")), CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<ClusterMetadataEntity> entries = await verify.ClusterMetadata.ToListAsync();
        entries.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "platform");
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ForMissingClusterOrKey_ThenUpdatesValue()
    {
        ClusterMetadataService service = CreateService();

        Result missingCluster = await service.UpdateAsync(
            "missing-cluster",
            "team",
            new ClusterMetadataContract { Value = "platform" },
            CancellationToken.None);
        missingCluster.Error!.Kind.Should().Be(ErrorKind.NotFound);

        await SeedClusterAsync(("team", "checkout"));

        Result missingKey = await service.UpdateAsync(
            TestData.ClusterId,
            "missing-key",
            new ClusterMetadataContract { Value = "platform" },
            CancellationToken.None);
        missingKey.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.ClusterId,
            "team",
            new ClusterMetadataContract { Value = "platform" },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterMetadataEntity entry = await verify.ClusterMetadata.SingleAsync();
        entry.Value.Should().Be("platform");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ForMissingClusterOrKey_ThenDeletesEntry()
    {
        ClusterMetadataService service = CreateService();

        Result missingCluster = await service.DeleteAsync("missing-cluster", "team", CancellationToken.None);
        missingCluster.Error!.Kind.Should().Be(ErrorKind.NotFound);

        await SeedClusterAsync(("team", "checkout"));

        Result missing = await service.DeleteAsync(TestData.ClusterId, "missing-key", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.ClusterId, "team", CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.ClusterMetadata.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAllAsync_ReturnsNotFound_WhenClusterIsMissingOrEmpty_ThenDeletesAllEntries()
    {
        ClusterMetadataService service = CreateService();

        Result missingCluster = await service.DeleteAllAsync("missing-cluster", CancellationToken.None);
        missingCluster.Error!.Kind.Should().Be(ErrorKind.NotFound);

        ClusterEntity cluster = TestData.NewCluster();
        await SeedAsync(context => context.Clusters.Add(cluster));

        Result empty = await service.DeleteAllAsync(TestData.ClusterId, CancellationToken.None);
        empty.Error!.Kind.Should().Be(ErrorKind.NotFound);

        using (TestYarpDataStore seed = CreateVerificationContext())
        {
            seed.ClusterMetadata.AddRange(
                new ClusterMetadataEntity { ClusterId = cluster.Id, Key = "team", Value = "checkout" },
                new ClusterMetadataEntity { ClusterId = cluster.Id, Key = "tier", Value = "gold" });
            await seed.SaveChangesAsync();
        }

        Result deleted = await service.DeleteAllAsync(TestData.ClusterId, CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.ClusterMetadata.CountAsync()).Should().Be(0);
    }

    private ClusterMetadataService CreateService() => new(Store, _metadataValidator);

    private static IValidator<ClusterMetadataMergeContract> CreateMetadataValidator()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddContractsValidator()
            .BuildServiceProvider();

        return provider.GetRequiredService<IValidator<ClusterMetadataMergeContract>>();
    }

    private async Task SeedClusterAsync(params (string Key, string Value)[] metadata)
    {
        ClusterEntity cluster = TestData.NewCluster();

        foreach ((string key, string value) in metadata)
        {
            cluster.Metadata.Add(new ClusterMetadataEntity
            {
                ClusterId = cluster.Id,
                Key = key,
                Value = value,
            });
        }

        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
