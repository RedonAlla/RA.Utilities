using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Clusters;

namespace RA.Utilities.Yarp.UI.Services.Tests.Clusters;

public sealed class DestinationMetadataServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ForMissingDestinationOrKey_ThenDeletesEntry()
    {
        await SeedDestinationWithMetadataAsync();

        DestinationMetadataService service = new(Store);

        Result missingDestination = await service.DeleteAsync(
            TestData.ClusterId,
            "missing",
            "region",
            CancellationToken.None);
        missingDestination.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingKey = await service.DeleteAsync(
            TestData.ClusterId,
            "orders-a",
            "missing-key",
            CancellationToken.None);
        missingKey.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(
            TestData.ClusterId,
            "orders-a",
            "region",
            CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.DestinationMetadata.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ForMissingDestinationOrKey_ThenUpdatesValue()
    {
        await SeedDestinationWithMetadataAsync();

        DestinationMetadataService service = new(Store);

        Result missingDestination = await service.UpdateAsync(
            TestData.ClusterId,
            "missing",
            "region",
            new DestinationMetadataContract { Value = "us" },
            CancellationToken.None);
        missingDestination.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingKey = await service.UpdateAsync(
            TestData.ClusterId,
            "orders-a",
            "missing-key",
            new DestinationMetadataContract { Value = "us" },
            CancellationToken.None);
        missingKey.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.ClusterId,
            "orders-a",
            "region",
            new DestinationMetadataContract { Value = "us" },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        DestinationMetadataEntity entry = await verify.DestinationMetadata.SingleAsync();
        entry.Value.Should().Be("us");
    }

    [Fact]
    public async Task DeleteAsync_ToleratesDuplicateDestinationNames()
    {
        await SeedDuplicateDestinationsWithMetadataAsync();

        Result deleted = await new DestinationMetadataService(Store).DeleteAsync(
            TestData.ClusterId,
            "orders-a",
            "region",
            CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.DestinationMetadata.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task UpdateAsync_ToleratesDuplicateDestinationNames()
    {
        await SeedDuplicateDestinationsWithMetadataAsync();

        Result updated = await new DestinationMetadataService(Store).UpdateAsync(
            TestData.ClusterId,
            "orders-a",
            "region",
            new DestinationMetadataContract { Value = "us" },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<DestinationMetadataEntity> entries = await verify.DestinationMetadata.ToListAsync();
        entries.Should().HaveCount(2);
        entries.Should().ContainSingle(entry => entry.Value == "us");
    }

    private async Task SeedDuplicateDestinationsWithMetadataAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();

        for (int index = 0; index < 2; index++)
        {
            DestinationEntity destination = TestData.NewDestination(clusterId: cluster.Id);
            destination.Metadata.Add(new DestinationMetadataEntity
            {
                Key = "region",
                Value = "eu",
            });

            cluster.Destinations.Add(destination);
        }

        await SeedAsync(context => context.Clusters.Add(cluster));
    }

    private async Task SeedDestinationWithMetadataAsync()
    {
        ClusterEntity cluster = TestData.NewCluster();
        DestinationEntity destination = TestData.NewDestination(clusterId: cluster.Id);
        destination.Metadata.Add(new DestinationMetadataEntity
        {
            Key = "region",
            Value = "eu",
        });

        cluster.Destinations.Add(destination);
        await SeedAsync(context => context.Clusters.Add(cluster));
    }
}
