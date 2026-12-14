using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Routes;

namespace RA.Utilities.Yarp.UI.Services.Tests.Routes;

public sealed class RouteMetadataServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task GetAsync_ReturnsNotFound_WhenMetadataIsEmpty()
    {
        await SeedRouteAsync();

        Result<Dictionary<string, string>> result = await new RouteMetadataService(Store)
            .GetAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task GetAsync_ReturnsStoredMetadata()
    {
        await SeedRouteAsync(("team", "checkout"));

        Result<Dictionary<string, string>> result = await new RouteMetadataService(Store)
            .GetAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().Contain("team", "checkout");
    }

    [Fact]
    public async Task MergeAsync_ReturnsNotFound_WhenRouteIsMissing()
    {
        Result<Dictionary<string, string>> result = await new RouteMetadataService(Store)
            .MergeAsync("missing-route", TestData.Metadata(("team", "checkout")), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task MergeAsync_AddsAndUpdatesEntries()
    {
        await SeedRouteAsync(("team", "checkout"), ("tier", "old"));

        Result<Dictionary<string, string>> result = await new RouteMetadataService(Store)
            .MergeAsync(
                TestData.RouteId,
                TestData.Metadata(("tier", "new"), ("owner", "gateway")),
                CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(
            TestData.Metadata(("team", "checkout"), ("tier", "new"), ("owner", "gateway")));

        using TestYarpDataStore verify = CreateVerificationContext();
        List<RouteMetadataEntity> entries = await verify.RouteMetadata.ToListAsync();
        entries.Should().Contain(entry => entry.Key == "tier" && entry.Value == "new");
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenMetadataIsEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteMetadataService(Store)
            .ReplaceAsync(TestData.RouteId, TestData.Metadata(("team", "checkout")), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_ReplacesAllEntries()
    {
        await SeedRouteAsync(("team", "checkout"), ("orphan", "old"));

        Result result = await new RouteMetadataService(Store)
            .ReplaceAsync(TestData.RouteId, TestData.Metadata(("team", "platform")), CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<RouteMetadataEntity> entries = await verify.RouteMetadata.ToListAsync();
        entries.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "platform");
    }

    [Fact]
    public async Task ReplaceAsync_AddsNewEntries_WhenRouteAlreadyHasMetadata()
    {
        await SeedRouteAsync(("team", "checkout"));

        Result result = await new RouteMetadataService(Store).ReplaceAsync(
            TestData.RouteId,
            TestData.Metadata(("team", "platform"), ("owner", "gateway")),
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<RouteMetadataEntity> entries = await verify.RouteMetadata.ToListAsync();
        entries.Should().HaveCount(2);
        entries.Should().Contain(entry => entry.Key == "team" && entry.Value == "platform");
        entries.Should().Contain(entry => entry.Key == "owner" && entry.Value == "gateway");
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ForMissingRouteOrKey_ThenUpdatesValue()
    {
        await SeedRouteAsync(("team", "checkout"));

        RouteMetadataService service = new(Store);

        Result missingRoute = await service.UpdateAsync(
            "missing-route",
            "team",
            new RouteMetadataContract { Value = "platform" },
            CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingKey = await service.UpdateAsync(
            TestData.RouteId,
            "missing-key",
            new RouteMetadataContract { Value = "platform" },
            CancellationToken.None);
        missingKey.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            "team",
            new RouteMetadataContract { Value = "platform" },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteMetadataEntity entry = await verify.RouteMetadata.SingleAsync();
        entry.Value.Should().Be("platform");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ForMissingRouteOrKey_ThenDeletesEntry()
    {
        await SeedRouteAsync(("team", "checkout"));

        RouteMetadataService service = new(Store);

        Result missingRoute = await service.DeleteAsync("missing-route", "team", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingKey = await service.DeleteAsync(TestData.RouteId, "missing-key", CancellationToken.None);
        missingKey.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.RouteId, "team", CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.RouteMetadata.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAllAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteMetadataService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAllAsync_DeletesAllEntries()
    {
        await SeedRouteAsync(("team", "checkout"), ("tier", "gold"));

        Result result = await new RouteMetadataService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.RouteMetadata.CountAsync()).Should().Be(0);
    }

    private async Task SeedRouteAsync(params (string Key, string Value)[] metadata)
    {
        RouteEntity route = TestData.NewRoute();

        foreach ((string key, string value) in metadata)
        {
            route.Metadata.Add(new RouteMetadataEntity
            {
                RouteId = route.Id,
                Key = key,
                Value = value,
            });
        }

        await SeedAsync(context => context.Routes.Add(route));
    }
}
