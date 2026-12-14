using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Routes;

namespace RA.Utilities.Yarp.UI.Services.Tests.Routes;

public sealed class RouteServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task CreateAsync_ReturnsConflict_WhenRouteExists()
    {
        RouteEntity existing = TestData.NewRoute();
        await SeedAsync(context => context.Routes.Add(existing));

        Result<RouteContract> result = await new RouteService(Store)
            .CreateAsync(TestData.NewRouteContract(clusterId: null), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
        result.Error.Message.Should().Contain(TestData.RouteId);
    }

    [Fact]
    public async Task CreateAsync_ReturnsValidationError_WhenClusterIsUnknown()
    {
        Result<RouteContract> result = await new RouteService(Store)
            .CreateAsync(TestData.NewRouteContract(clusterId: "missing-cluster"), CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(RouteContract.ClusterId));
    }

    [Fact]
    public async Task CreateAsync_PersistsRouteGraphAndResolvesCluster()
    {
        ClusterEntity cluster = TestData.NewCluster();
        await SeedAsync(context => context.Clusters.Add(cluster));

        RouteContract request = new()
        {
            RouteId = TestData.RouteId,
            ClusterId = TestData.ClusterId,
            Order = 5,
            Match = new RouteMatchBaseContract
            {
                Methods = ["GET", "POST"],
                Hosts = ["*.example.com"],
                Path = "/api/orders/{**catch-all}",
                Headers =
                [
                    new RouteHeaderBaseContract
                    {
                        Name = "x-tenant",
                        Values = ["orders"],
                        Mode = HeaderMatchMode.ExactHeader,
                        IsCaseSensitive = true,
                    },
                ],
                QueryParameters =
                [
                    new RouteQueryParameterBaseContract
                    {
                        Name = "version",
                        Values = ["1"],
                        Mode = QueryParameterMatchMode.Prefix,
                        IsCaseSensitive = false,
                    },
                ],
            },
            Metadata = TestData.Metadata(("team", "checkout")),
            Transforms =
            [
                new Dictionary<string, string> { ["PathRemovePrefix"] = "/api" },
                new Dictionary<string, string> { ["RequestHeader"] = "X-From" },
            ],
            AuthorizationPolicy = "Default",
            RateLimiterPolicy = "Default",
            OutputCachePolicy = "Default",
            Timeout = System.TimeSpan.FromSeconds(5),
            CorsPolicy = "Default",
            MaxRequestBodySize = 1024,
        };

        Result<RouteContract> result = await new RouteService(Store)
            .CreateAsync(request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.ClusterId.Should().Be(TestData.ClusterId);

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity route = await verify.Routes
            .Include(entity => entity.Match)
            .ThenInclude(match => match.Hosts)
            .Include(entity => entity.Match)
            .ThenInclude(match => match.Headers)
            .Include(entity => entity.Match)
            .ThenInclude(match => match.QueryParameters)
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Transforms)
            .SingleAsync();

        route.ClusterId.Should().Be(cluster.Id);
        route.Match.Methods.Should().Equal("GET", "POST");
        route.Match.Hosts.Should().ContainSingle().Which.Host.Should().Be("*.example.com");
        route.Match.Headers.Should().ContainSingle().Which.Name.Should().Be("x-tenant");
        route.Match.QueryParameters.Should().ContainSingle().Which.Mode.Should().Be(QueryParameterMatchMode.Prefix);
        route.Metadata.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "checkout");
        route.Transforms.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateAsync_AllowsAnonymousRoute()
    {
        Result<RouteContract> result = await new RouteService(Store)
            .CreateAsync(TestData.NewRouteContract(clusterId: null), CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.ClusterId.Should().BeNull();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity route = await verify.Routes.SingleAsync();
        route.ClusterId.Should().BeNull();
    }

    [Fact]
    public async Task GetAsync_ReturnsNotFound_ThenReturnsRouteWithClusterId()
    {
        ClusterEntity cluster = TestData.NewCluster();
        RouteEntity route = TestData.NewRoute(cluster: cluster);
        await SeedAsync(context =>
        {
            context.Clusters.Add(cluster);
            context.Routes.Add(route);
        });

        RouteService service = new(Store);

        Result<RouteContract> missing = await service.GetAsync("missing-route", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result<RouteContract> result = await service.GetAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.RouteId.Should().Be(TestData.RouteId);
        result.Value.ClusterId.Should().Be(TestData.ClusterId);
        result.Value.Match.Should().NotBeNull();
        result.Value.Match.Path.Should().Be("/api/orders/{**catch-all}");
    }

    [Fact]
    public async Task ListAsync_ReturnsRoutesOrderedByIdWithClusterIds()
    {
        ClusterEntity betaCluster = TestData.NewCluster("beta-cluster");
        ClusterEntity alphaCluster = TestData.NewCluster("alpha-cluster");
        RouteEntity betaRoute = TestData.NewRoute("beta-route", betaCluster);
        RouteEntity alphaRoute = TestData.NewRoute("alpha-route", alphaCluster);

        await SeedAsync(context =>
        {
            context.Clusters.AddRange(alphaCluster, betaCluster);
            context.Routes.AddRange(alphaRoute, betaRoute);
        });

        Result<IReadOnlyList<RouteContract>> result = await new RouteService(Store)
            .ListAsync(CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Select(route => route.RouteId).Should().Equal("alpha-route", "beta-route");
        result.Value.Select(route => route.ClusterId).Should().Equal("alpha-cluster", "beta-cluster");
    }

    [Fact]
    public async Task ReplaceAsync_RejectsRouteIdMismatch()
    {
        Result result = await new RouteService(Store).ReplaceAsync(
            TestData.RouteId,
            TestData.NewRouteContract("other-route"),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(RouteContract.RouteId));
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsNotFound_WhenRouteIsMissing()
    {
        Result result = await new RouteService(Store).ReplaceAsync(
            TestData.RouteId,
            TestData.NewRouteContract(),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.NotFound);
    }

    [Fact]
    public async Task ReplaceAsync_ReturnsValidationError_WhenClusterIsUnknown()
    {
        RouteEntity route = TestData.NewRoute();
        await SeedAsync(context => context.Routes.Add(route));

        Result result = await new RouteService(Store).ReplaceAsync(
            TestData.RouteId,
            TestData.NewRouteContract(clusterId: "missing-cluster"),
            CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey(nameof(RouteContract.ClusterId));
    }

    [Fact]
    public async Task ReplaceAsync_ReplacesRouteGraph()
    {
        ClusterEntity cluster = TestData.NewCluster();
        RouteEntity route = TestData.NewRoute(cluster: cluster);
        route.Metadata.Add(new RouteMetadataEntity { RouteId = route.Id, Key = "old", Value = "value" });
        route.Transforms.Add(new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = 0,
            Key = "PathRemovePrefix",
            Value = "/old",
        });

        await SeedAsync(context =>
        {
            context.Clusters.Add(cluster);
            context.Routes.Add(route);
        });

        RouteContract request = new()
        {
            RouteId = TestData.RouteId,
            ClusterId = null,
            Match = new RouteMatchBaseContract
            {
                Path = "/v2/{**catch-all}",
                Methods = ["GET"],
            },
            Metadata = TestData.Metadata(("team", "platform")),
            Transforms =
            [
                new Dictionary<string, string> { ["PathRemovePrefix"] = "/v2" },
            ],
        };

        Result result = await new RouteService(Store)
            .ReplaceAsync(TestData.RouteId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity persisted = await verify.Routes
            .Include(entity => entity.Match)
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Transforms)
            .SingleAsync();

        persisted.ClusterId.Should().BeNull();
        persisted.Match.Path.Should().Be("/v2/{**catch-all}");
        persisted.Match.Methods.Should().Equal("GET");
        persisted.Metadata.Should().ContainSingle(entry => entry.Key == "team" && entry.Value == "platform");
        persisted.Transforms.Should().ContainSingle().Which.Value.Should().Be("/v2");
    }

    [Fact]
    public async Task CreateThenGetAsync_AppliesMatchDefaults()
    {
        RouteContract request = new()
        {
            RouteId = TestData.RouteId,
            ClusterId = null,
            Match = new RouteMatchBaseContract
            {
                Path = "/api/{**catch-all}",
                Headers =
                [
                    new RouteHeaderBaseContract { Name = "x-tenant" },
                ],
                QueryParameters =
                [
                    new RouteQueryParameterBaseContract { Name = "version" },
                ],
            },
        };

        await new RouteService(Store).CreateAsync(request, CancellationToken.None);

        Result<RouteContract> result = await new RouteService(Store)
            .GetAsync(TestData.RouteId, CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Match.Should().NotBeNull();
        result.Value.Match.Methods.Should().BeNull();
        result.Value.Match.Hosts.Should().BeNull();
        result.Value.Metadata.Should().BeNull();
        result.Value.Transforms.Should().BeNull();

        RouteHeaderBaseContract header = result.Value.Match.Headers.Should().ContainSingle().Subject;
        header.Values.Should().BeNull();
        header.Mode.Should().Be(HeaderMatchMode.ExactHeader);
        header.IsCaseSensitive.Should().BeFalse();

        RouteQueryParameterBaseContract query = result.Value.Match.QueryParameters.Should().ContainSingle().Subject;
        query.Values.Should().BeNull();
        query.Mode.Should().Be(QueryParameterMatchMode.Exact);
        query.IsCaseSensitive.Should().BeFalse();
    }

    [Fact]
    public async Task ReplaceAsync_AddsUpdatesAndRemovesMetadataAndTransforms()
    {
        RouteEntity route = TestData.NewRoute();
        route.Metadata.Add(new RouteMetadataEntity { RouteId = route.Id, Key = "team", Value = "old" });
        route.Metadata.Add(new RouteMetadataEntity { RouteId = route.Id, Key = "owner", Value = "legacy" });
        route.Transforms.Add(new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = 0,
            Key = "PathRemovePrefix",
            Value = "/old",
        });
        route.Transforms.Add(new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = 1,
            Key = "Remove",
            Value = "x-internal",
        });

        await SeedAsync(context => context.Routes.Add(route));

        RouteContract request = new()
        {
            RouteId = TestData.RouteId,
            Match = new RouteMatchBaseContract { Path = "/api/orders/{**catch-all}" },
            Metadata = TestData.Metadata(("team", "platform"), ("owner", "new")),
            Transforms =
            [
                new Dictionary<string, string> { ["PathRemovePrefix"] = "/v2" },
                new Dictionary<string, string> { ["RequestHeader"] = "X-From" },
            ],
        };

        Result result = await new RouteService(Store)
            .ReplaceAsync(TestData.RouteId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity persisted = await verify.Routes
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Transforms)
            .SingleAsync();

        persisted.Metadata.Should().HaveCount(2);
        persisted.Metadata.Should().Contain(entry => entry.Key == "team" && entry.Value == "platform");
        persisted.Metadata.Should().Contain(entry => entry.Key == "owner" && entry.Value == "new");

        persisted.Transforms.Should().HaveCount(2);
        persisted.Transforms.Should().Contain(entry => entry.Position == 0
            && entry.Key == "PathRemovePrefix"
            && entry.Value == "/v2");
        persisted.Transforms.Should().Contain(entry => entry.Position == 1
            && entry.Key == "RequestHeader"
            && entry.Value == "X-From");
    }

    [Fact]
    public async Task ReplaceAsync_ClearsMetadataAndTransforms_WhenOmitted()
    {
        RouteEntity route = TestData.NewRoute();
        route.Metadata.Add(new RouteMetadataEntity { RouteId = route.Id, Key = "team", Value = "checkout" });
        route.Transforms.Add(new RouteTransformEntity
        {
            RouteId = route.Id,
            Position = 0,
            Key = "PathRemovePrefix",
            Value = "/old",
        });

        await SeedAsync(context => context.Routes.Add(route));

        RouteContract request = new()
        {
            RouteId = TestData.RouteId,
            Match = new RouteMatchBaseContract { Path = "/api/orders/{**catch-all}" },
        };

        Result result = await new RouteService(Store)
            .ReplaceAsync(TestData.RouteId, request, CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity persisted = await verify.Routes
            .Include(entity => entity.Metadata)
            .Include(entity => entity.Transforms)
            .SingleAsync();

        persisted.Metadata.Should().BeEmpty();
        persisted.Transforms.Should().BeEmpty();
        (await verify.RouteMetadata.CountAsync()).Should().Be(0);
        (await verify.RouteTransforms.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsNotFound_ThenDeletesRoute()
    {
        RouteEntity route = TestData.NewRoute();
        await SeedAsync(context => context.Routes.Add(route));

        RouteService service = new(Store);

        Result missing = await service.DeleteAsync("missing-route", CancellationToken.None);
        missing.Error!.Kind.Should().Be(ErrorKind.NotFound);

        Result deleted = await service.DeleteAsync(TestData.RouteId, CancellationToken.None);

        deleted.Succeeded.Should().BeTrue();

        using TestYarpDataStore verify = CreateVerificationContext();
        (await verify.Routes.CountAsync()).Should().Be(0);
    }
}
