using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Routes;

namespace RA.Utilities.Yarp.UI.Services.Tests.Routes;

public sealed class RouteMatchHeaderServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenRouteIsMissing()
    {
        Result<RouteHeaderBaseContract> result = await new RouteMatchHeaderService(Store).CreateAsync(
            "missing-route",
            new RouteHeaderBaseContract { Name = "x-tenant" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_AppliesDefaultsAndPersistsHeader()
    {
        await SeedRouteAsync();

        Result<RouteHeaderBaseContract> result = await new RouteMatchHeaderService(Store).CreateAsync(
            TestData.RouteId,
            new RouteHeaderBaseContract { Name = "x-tenant", Values = ["orders"] },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Mode.Should().Be(HeaderMatchMode.ExactHeader);
        result.Value.IsCaseSensitive.Should().BeFalse();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteHeaderEntity header = await verify.Set<RouteHeaderEntity>().SingleAsync();
        header.Name.Should().Be("x-tenant");
        header.Values.Should().Equal("orders");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_ForMissingRouteOrHeader_ThenMatchesNameCaseInsensitively()
    {
        await SeedRouteAsync(new RouteHeaderEntity
        {
            Name = "X-Tenant",
            Values = ["orders"],
        });

        RouteMatchHeaderService service = new(Store);

        Result<RouteHeaderBaseContract> missingRoute = await service
            .GetAsync("missing-route", "X-Tenant", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteHeaderBaseContract> missingHeader = await service
            .GetAsync(TestData.RouteId, "missing", CancellationToken.None);
        missingHeader.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteHeaderBaseContract> result = await service
            .GetAsync(TestData.RouteId, "x-tenant", CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Name.Should().Be("X-Tenant");
        result.Value.Values.Should().Equal("orders");
    }

    [Fact]
    public async Task ListAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result<IReadOnlyList<RouteHeaderBaseContract>> result = await new RouteMatchHeaderService(Store)
            .ListAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ListAsync_ReturnsHeadersOrderedByName()
    {
        await SeedRouteAsync(
            new RouteHeaderEntity { Name = "beta" },
            new RouteHeaderEntity { Name = "alpha" });

        Result<IReadOnlyList<RouteHeaderBaseContract>> result = await new RouteMatchHeaderService(Store)
            .ListAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Select(header => header.Name).Should().Equal("alpha", "beta");
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ThenAppliesDefaults()
    {
        await SeedRouteAsync(new RouteHeaderEntity
        {
            Name = "x-tenant",
            Values = ["orders"],
            Mode = HeaderMatchMode.Contains,
            IsCaseSensitive = true,
        });

        RouteMatchHeaderService service = new(Store);

        Result missingRoute = await service.UpdateAsync(
            "missing-route",
            "x-tenant",
            new RouteHeaderUpdateContract { Values = ["platform"] },
            CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingHeader = await service.UpdateAsync(
            TestData.RouteId,
            "missing",
            new RouteHeaderUpdateContract { Values = ["platform"] },
            CancellationToken.None);
        missingHeader.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            "x-tenant",
            new RouteHeaderUpdateContract { Values = ["platform"] },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteHeaderEntity header = await verify.Set<RouteHeaderEntity>().SingleAsync();
        header.Values.Should().Equal("platform");
        header.Mode.Should().Be(HeaderMatchMode.ExactHeader);
        header.IsCaseSensitive.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ThenMatchesNameCaseInsensitively()
    {
        await SeedRouteAsync(new RouteHeaderEntity { Name = "X-Tenant" });
        RouteMatchHeaderService service = new(Store);

        Result missingRoute = await service.DeleteAsync("missing-route", "X-Tenant", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingHeader = await service.DeleteAsync(TestData.RouteId, "missing", CancellationToken.None);
        missingHeader.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.RouteId, "x-tenant", CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteHeaderEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAllAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteMatchHeaderService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task DeleteAllAsync_DeletesHeaders()
    {
        await SeedRouteAsync(
            new RouteHeaderEntity { Name = "x-tenant" },
            new RouteHeaderEntity { Name = "x-region" });

        Result deleted = await new RouteMatchHeaderService(Store)
            .DeleteAllAsync(TestData.RouteId, CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteHeaderEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task ReplaceAllAsync_ReturnsNotFound_WhenEmpty()
    {
        await SeedRouteAsync();

        Result result = await new RouteMatchHeaderService(Store).ReplaceAllAsync(
            TestData.RouteId,
            [new RouteHeaderBaseContract { Name = "x-tenant" }],
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAllAsync_ReplacesHeaders()
    {
        await SeedRouteAsync(new RouteHeaderEntity { Name = "old-header" });

        Result replaced = await new RouteMatchHeaderService(Store).ReplaceAllAsync(
            TestData.RouteId,
            [
                new RouteHeaderBaseContract { Name = "x-tenant", Values = ["orders"] },
                new RouteHeaderBaseContract { Name = "x-region", Mode = HeaderMatchMode.Exists },
            ],
            CancellationToken.None);

        replaced.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        List<RouteHeaderEntity> headers = await verify.Set<RouteHeaderEntity>().ToListAsync();
        headers.Select(header => header.Name).Should().BeEquivalentTo("x-tenant", "x-region");
    }

    [Fact]
    public async Task CreateAsync_ReturnsValidation_WhenNameDiffersOnlyByCase()
    {
        await SeedRouteAsync(new RouteHeaderEntity { Name = "x-tenant" });

        Result<RouteHeaderBaseContract> result = await new RouteMatchHeaderService(Store).CreateAsync(
            TestData.RouteId,
            new RouteHeaderBaseContract { Name = "X-Tenant" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteHeaderEntity>().CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task SeedingExactDuplicateNames_IsRejectedByUniqueIndex()
    {
        await Assert.ThrowsAsync<DbUpdateException>(() => SeedRouteAsync(
            new RouteHeaderEntity { Name = "x-tenant" },
            new RouteHeaderEntity { Name = "x-tenant" }));
    }

    [Fact]
    public async Task ReplaceAllAsync_ReturnsValidation_WhenRequestHasDuplicateNames()
    {
        await SeedRouteAsync(new RouteHeaderEntity { Name = "old-header" });

        Result result = await new RouteMatchHeaderService(Store).ReplaceAllAsync(
            TestData.RouteId,
            [
                new RouteHeaderBaseContract { Name = "X-Tenant" },
                new RouteHeaderBaseContract { Name = "x-tenant" },
            ],
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteHeaderEntity>().SingleAsync()).Name.Should().Be("old-header");
    }

    [Fact]
    public async Task GetUpdateDelete_TolerateDuplicateStoredNames()
    {
        await SeedRouteAsync(
            new RouteHeaderEntity { Name = "X-Tenant", Values = ["orders"] },
            new RouteHeaderEntity { Name = "x-tenant", Values = ["platform"] });

        RouteMatchHeaderService service = new(Store);

        Result<RouteHeaderBaseContract> fetched = await service
            .GetAsync(TestData.RouteId, "x-tenant", CancellationToken.None);
        fetched.Succeeded.Should().BeTrue();
        fetched.Value.Name.Should().BeOneOf("X-Tenant", "x-tenant");

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            "x-tenant",
            new RouteHeaderUpdateContract { Values = ["updated"] },
            CancellationToken.None);
        updated.Succeeded.Should().BeTrue();

        Result deleted = await service.DeleteAsync(TestData.RouteId, "x-tenant", CancellationToken.None);
        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteHeaderEntity>().CountAsync()).Should().Be(1);
    }

    private async Task SeedRouteAsync(params RouteHeaderEntity[] headers)
    {
        RouteEntity route = TestData.NewRoute();

        foreach (RouteHeaderEntity header in headers)
            route.Match.Headers.Add(header);

        await SeedAsync(context => context.Routes.Add(route));
    }
}
