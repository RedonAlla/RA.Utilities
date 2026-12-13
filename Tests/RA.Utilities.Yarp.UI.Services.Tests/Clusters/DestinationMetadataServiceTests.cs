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
