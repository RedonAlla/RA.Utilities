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

public sealed class RouteMatchQueryParameterServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsNotFound_WhenRouteIsMissing()
    {
        Result<RouteQueryParameterBaseContract> result = await new RouteMatchQueryParameterService(Store).CreateAsync(
            "missing-route",
            new RouteQueryParameterBaseContract { Name = "version" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task CreateAsync_AppliesDefaultsAndPersistsParameter()
    {
        await SeedRouteAsync();

        Result<RouteQueryParameterBaseContract> result = await new RouteMatchQueryParameterService(Store).CreateAsync(
            TestData.RouteId,
            new RouteQueryParameterBaseContract { Name = "version", Values = ["1"] },
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Mode.Should().Be(QueryParameterMatchMode.Exact);
        result.Value.IsCaseSensitive.Should().BeFalse();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteQueryParameterEntity parameter = await verify.Set<RouteQueryParameterEntity>().SingleAsync();
        parameter.Name.Should().Be("version");
        parameter.Values.Should().Equal("1");
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_ForMissingRouteOrParameter_ThenMatchesNameCaseInsensitively()
    {
        await SeedRouteAsync(new RouteQueryParameterEntity
        {
            Name = "Version",
            Values = ["1"],
            Mode = QueryParameterMatchMode.Prefix,
        });

        RouteMatchQueryParameterService service = new(Store);

        Result<RouteQueryParameterBaseContract> missingRoute = await service
            .GetAsync("missing-route", "Version", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteQueryParameterBaseContract> missingParameter = await service
            .GetAsync(TestData.RouteId, "missing", CancellationToken.None);
        missingParameter.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteQueryParameterBaseContract> result = await service
            .GetAsync(TestData.RouteId, "version", CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Name.Should().Be("Version");
        result.Value.Values.Should().Equal("1");
        result.Value.Mode.Should().Be(QueryParameterMatchMode.Prefix);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_ThenAppliesDefaults()
    {
        await SeedRouteAsync(new RouteQueryParameterEntity
        {
            Name = "version",
            Values = ["1"],
            Mode = QueryParameterMatchMode.Contains,
            IsCaseSensitive = true,
        });

        RouteMatchQueryParameterService service = new(Store);

        Result missingRoute = await service.UpdateAsync(
            "missing-route",
            "version",
            new RouteQueryParameterUpdateContract { Values = ["2"] },
            CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingParameter = await service.UpdateAsync(
            TestData.RouteId,
            "missing",
            new RouteQueryParameterUpdateContract { Values = ["2"] },
            CancellationToken.None);
        missingParameter.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            "version",
            new RouteQueryParameterUpdateContract { Values = ["2"] },
            CancellationToken.None);

        updated.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteQueryParameterEntity parameter = await verify.Set<RouteQueryParameterEntity>().SingleAsync();
        parameter.Values.Should().Equal("2");
        parameter.Mode.Should().Be(QueryParameterMatchMode.Exact);
        parameter.IsCaseSensitive.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ThenMatchesNameCaseInsensitively()
    {
        await SeedRouteAsync(new RouteQueryParameterEntity { Name = "Version" });
        RouteMatchQueryParameterService service = new(Store);

        Result missingRoute = await service.DeleteAsync("missing-route", "Version", CancellationToken.None);
        missingRoute.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result missingParameter = await service.DeleteAsync(TestData.RouteId, "missing", CancellationToken.None);
        missingParameter.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.RouteId, "version", CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteQueryParameterEntity>().CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task CreateAsync_ReturnsValidation_WhenNameDiffersOnlyByCase()
    {
        await SeedRouteAsync(new RouteQueryParameterEntity { Name = "version" });

        Result<RouteQueryParameterBaseContract> result = await new RouteMatchQueryParameterService(Store).CreateAsync(
            TestData.RouteId,
            new RouteQueryParameterBaseContract { Name = "Version" },
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteQueryParameterEntity>().CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task SeedingExactDuplicateNames_IsRejectedByUniqueIndex()
    {
        await Assert.ThrowsAsync<DbUpdateException>(() => SeedRouteAsync(
            new RouteQueryParameterEntity { Name = "version" },
            new RouteQueryParameterEntity { Name = "version" }));
    }

    [Fact]
    public async Task GetUpdateDelete_TolerateDuplicateStoredNames()
    {
        await SeedRouteAsync(
            new RouteQueryParameterEntity { Name = "Version", Values = ["1"] },
            new RouteQueryParameterEntity { Name = "version", Values = ["2"] });

        RouteMatchQueryParameterService service = new(Store);

        Result<RouteQueryParameterBaseContract> fetched = await service
            .GetAsync(TestData.RouteId, "version", CancellationToken.None);
        fetched.Succeeded.Should().BeTrue();
        fetched.Value.Name.Should().BeOneOf("Version", "version");

        Result updated = await service.UpdateAsync(
            TestData.RouteId,
            "version",
            new RouteQueryParameterUpdateContract { Values = ["updated"] },
            CancellationToken.None);
        updated.Succeeded.Should().BeTrue();

        Result deleted = await service.DeleteAsync(TestData.RouteId, "version", CancellationToken.None);
        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Set<RouteQueryParameterEntity>().CountAsync()).Should().Be(1);
    }

    private async Task SeedRouteAsync(params RouteQueryParameterEntity[] parameters)
    {
        RouteEntity route = TestData.NewRoute();

        foreach (RouteQueryParameterEntity parameter in parameters)
            route.Match.QueryParameters.Add(parameter);

        await SeedAsync(context => context.Routes.Add(route));
    }
}
