using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Routes;

namespace RA.Utilities.Yarp.UI.Services.Tests.Routes;

public sealed class RouteTransformServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenRouteIsMissing()
    {
        Result<RouteTransformContract> result = await new RouteTransformService(Store).CreateAsync(
            "missing-route",
            new RouteTransformContract
            {
                Position = 0,
                Key = "PathRemovePrefix",
                Value = "/api",
            },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicatePositionAndKey()
    {
        await SeedRouteAsync((0, "PathRemovePrefix", "/api"));

        Result<RouteTransformContract> result = await new RouteTransformService(Store).CreateAsync(
            TestData.RouteId,
            new RouteTransformContract
            {
                Position = 0,
                Key = "PathRemovePrefix",
                Value = "/other",
            },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(RouteTransformContract.Key));
    }

    [Fact]
    public async Task CreateAsync_PersistsTransform()
    {
        await SeedRouteAsync();

        Result<RouteTransformContract> result = await new RouteTransformService(Store).CreateAsync(
            TestData.RouteId,
            new RouteTransformContract
            {
                Position = 1,
                Key = "RequestHeader",
                Value = "X-From",
            },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteTransformEntity transform = await verify.RouteTransforms.SingleAsync();
        transform.Position.Should().Be(1);
        transform.Key.Should().Be("RequestHeader");
        transform.Value.Should().Be("X-From");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_ForMissingRouteOrEntry_ThenReturnsTransform()
    {
        await SeedRouteAsync((0, "PathRemovePrefix", "/api"));

        RouteTransformService service = new(Store);

        Result<RouteTransformContract> missingRoute = await service
            .GetAsync("missing-route", 0, "PathRemovePrefix", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteTransformContract> missingEntry = await service
            .GetAsync(TestData.RouteId, 0, "missing", CancellationToken.None);
        missingEntry.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteTransformContract> result = await service
            .GetAsync(TestData.RouteId, 0, "PathRemovePrefix", CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Value.Should().Be("/api");
    }

    [Fact]
    public async Task ListAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result<IReadOnlyList<RouteTransformContract>> result = await new RouteTransformService(Store)
            .ListAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ListAsync_ReturnsTransformsOrderedByPositionAndKey()
    {
        await SeedRouteAsync(
            (1, "RequestHeader", "X-From"),
            (0, "PathRemovePrefix", "/api"),
            (1, "RequestHeaderRemove", "X-Host"));

        Result<IReadOnlyList<RouteTransformContract>> result = await new RouteTransformService(Store)
            .ListAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Select(transform => transform.Key).Should().Equal(
            "PathRemovePrefix",
            "RequestHeader",
            "RequestHeaderRemove");
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ForMissingRouteOrEntry_ThenUpdatesValue()
    {
        await SeedRouteAsync((0, "PathRemovePrefix", "/api"));

        RouteTransformService service = new(Store);

        Result missingRoute = await service.UpdateAsync(
            "missing-route",
            0,
            "PathRemovePrefix",
            new RouteTransformUpdateContract { Value = "/v2" },
            CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingEntry = await service.UpdateAsync(
            TestData.RouteId,
            0,
            "missing",
            new RouteTransformUpdateContract { Value = "/v2" },
            CancellationToken.None);
        missingEntry.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            0,
            "PathRemovePrefix",
            new RouteTransformUpdateContract { Value = "/v2" },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteTransformEntity transform = await verify.RouteTransforms.SingleAsync();
        transform.Value.Should().Be("/v2");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ForMissingRouteOrEntry_ThenDeletesTransform()
    {
        await SeedRouteAsync((0, "PathRemovePrefix", "/api"));

        RouteTransformService service = new(Store);

        Result missingRoute = await service.DeleteAsync(
            "missing-route",
            0,
            "PathRemovePrefix",
            CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingEntry = await service.DeleteAsync(
            TestData.RouteId,
            0,
            "missing",
            CancellationToken.None);
        missingEntry.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(
            TestData.RouteId,
            0,
            "PathRemovePrefix",
            CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.RouteTransforms.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAllAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteTransformService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAllAsync_DeletesTransforms()
    {
        await SeedRouteAsync(
            (0, "PathRemovePrefix", "/api"),
            (1, "RequestHeader", "X-From"));

        Result result = await new RouteTransformService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.RouteTransforms.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task ReplaceAllAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteTransformService(Store).ReplaceAllAsync(
            TestData.RouteId,
            [new RouteTransformContract { Position = 0, Key = "PathRemovePrefix", Value = "/api" }],
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAllAsync_ReplacesTransforms()
    {
        await SeedRouteAsync((0, "PathRemovePrefix", "/old"));

        Result replaced = await new RouteTransformService(Store).ReplaceAllAsync(
            TestData.RouteId,
            [
                new RouteTransformContract { Position = 0, Key = "PathRemovePrefix", Value = "/api" },
                new RouteTransformContract { Position = 1, Key = "RequestHeader", Value = "X-From" },
            ],
            CancellationToken.None);

        replaced.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<RouteTransformEntity> transforms = await verify.RouteTransforms.ToListAsync();
        transforms.Select(transform => transform.Key).Should().BeEquivalentTo("PathRemovePrefix", "RequestHeader");
    }

    private async Task SeedRouteAsync(params (int Position, string Key, string Value)[] transforms)
    {
        RouteEntity route = TestData.NewRoute();

        foreach ((int position, string key, string value) in transforms)
        {
            route.Transforms.Add(new RouteTransformEntity
            {
                RouteId = route.Id,
                Position = position,
                Key = key,
                Value = value,
            });
        }

        await SeedAsync(context => context.Routes.Add(route));
    }
}
