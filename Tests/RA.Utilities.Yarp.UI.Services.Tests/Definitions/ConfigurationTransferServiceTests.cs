using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services.Definitions;

namespace RA.Utilities.Yarp.UI.Services.Tests.Definitions;

public sealed class ConfigurationTransferServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task ExportAsync_WritesClustersAndRoutes()
    {
        ClusterEntity cluster = TestData.NewCluster();
        cluster.Destinations.Add(TestData.NewDestination(clusterId: cluster.Id));
        RouteEntity route = TestData.NewRoute(cluster: cluster);

        await SeedAsync(context =>
        {
            context.Clusters.Add(cluster);
            context.Routes.Add(route);
        });

        Result<byte[]> result = await CreateService().ExportAsync(CancellationToken.None);

        result.Succeeded.Should().BeTrue();

        ProxyConfigFileContract? file = JsonSerializer.Deserialize<ProxyConfigFileContract>(
            result.Value,
            new JsonOptions().SerializerOptions);

        file.Should().NotBeNull();
        file.ReverseProxy.Should().NotBeNull();
        file.ReverseProxy.Clusters.Should().ContainKey(TestData.ClusterId);
        file.ReverseProxy.Routes.Should().ContainKey(TestData.RouteId);
        file.ReverseProxy.Routes[TestData.RouteId].ClusterId.Should().Be(TestData.ClusterId);
        file.ReverseProxy.Clusters[TestData.ClusterId].Destinations.Should().ContainKey("orders-a");
    }

    [Fact]
    public async Task ImportAsync_ImportsClustersAndRoutes()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "LoadBalancingPolicy": "RoundRobin",
                "Destinations": {
                  "orders-a": { "Address": "https://orders-a.internal/" }
                }
              }
            },
            "Routes": {
              "orders-api": {
                "ClusterId": "orders-cluster",
                "Match": { "Path": "/api/orders/{**catch-all}" }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Succeeded.Should().BeTrue();
        result.Value.Clusters.Should().Equal(TestData.ClusterId);
        result.Value.Routes.Should().Equal(TestData.RouteId);

        using TestYarpDataStore verify = CreateVerificationContext();
        ClusterEntity cluster = await verify.Clusters
            .Include(entity => entity.Destinations)
            .SingleAsync();
        RouteEntity route = await verify.Routes.SingleAsync();

        cluster.ClusterId.Should().Be(TestData.ClusterId);
        cluster.Destinations.Should().ContainSingle().Which.Name.Should().Be("orders-a");
        route.ClusterId.Should().Be(cluster.Id);
    }

    [Fact]
    public async Task ImportAsync_ResolvesStoredCluster()
    {
        ClusterEntity existing = TestData.NewCluster("stored-cluster");
        await SeedAsync(context => context.Clusters.Add(existing));

        const string json = """
        {
          "ReverseProxy": {
            "Routes": {
              "orders-api": {
                "ClusterId": "stored-cluster",
                "Match": { "Path": "/api/orders/{**catch-all}" }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Succeeded.Should().BeTrue();
        result.Value.Clusters.Should().BeEmpty();
        result.Value.Routes.Should().Equal(TestData.RouteId);

        using TestYarpDataStore verify = CreateVerificationContext();
        RouteEntity route = await verify.Routes.SingleAsync();
        route.ClusterId.Should().Be(existing.Id);
    }

    [Fact]
    public async Task ImportAsync_ReturnsConflict_WhenDefinitionExists()
    {
        await SeedAsync(context => context.Clusters.Add(TestData.NewCluster()));

        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "Destinations": {
                  "orders-a": { "Address": "https://orders-a.internal/" }
                }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
        result.Error.Message.Should().Contain(TestData.ClusterId);
    }

    [Fact]
    public async Task ImportAsync_UnknownClusterReference_DoesNotTrackOrSavePartialConfiguration()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "Destinations": {
                  "orders-a": { "Address": "https://orders-a.internal/" }
                }
              }
            },
            "Routes": {
              "orders-api": {
                "ClusterId": "missing-cluster",
                "Match": { "Path": "/api/orders/{**catch-all}" }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Succeeded.Should().BeFalse();
        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("Routes['orders-api'].ClusterId");

        Store.ChangeTracker.Entries().Should().BeEmpty();
        (await Store.Clusters.CountAsync()).Should().Be(0);
        (await Store.Routes.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task ImportAsync_ReturnsInvalid_WhenJsonIsMalformed()
    {
        Result<ImportResultContract> result = await ImportAsync("{ not-json");

        result.Error!.Kind.Should().Be(ErrorKind.Invalid);
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenReverseProxySectionIsMissing()
    {
        Result<ImportResultContract> result = await ImportAsync("{}");

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("ReverseProxy");
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenFileIsEmpty()
    {
        await using var stream = new MemoryStream();

        Result<ImportResultContract> result = await CreateService()
            .ImportAsync(stream, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("file");
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenNoDefinitionsArePresent()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {},
            "Routes": {}
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("ReverseProxy");
    }

    [Fact]
    public async Task ImportAsync_ReturnsPrefixedValidatorErrors_WithoutTrackingEntities()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "LoadBalancingPolicy": ""
              }
            },
            "Routes": {
              "orders-api": {
                "ClusterId": "orders-cluster"
              }
            }
          }
        }
        """;

        var clusterValidator = new InlineValidator<ClusterContract>();
        clusterValidator.RuleFor(cluster => cluster.LoadBalancingPolicy).NotEmpty();

        var routeValidator = new InlineValidator<RouteContract>();
        routeValidator.RuleFor(route => route.Match).NotNull();

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        Result<ImportResultContract> result = await CreateService(clusterValidator, routeValidator)
            .ImportAsync(stream, CancellationToken.None);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("Clusters['orders-cluster'].LoadBalancingPolicy");
        result.Error.Errors.Should().ContainKey("Routes['orders-api'].Match");
        Store.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenClusterEntryIsNull()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": null
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors!["Clusters['orders-cluster']"]
            .Should().Equal("The cluster definition must not be null.");
        Store.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenRouteEntryIsNull()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Routes": {
              "orders-api": null
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors!["Routes['orders-api']"]
            .Should().Equal("The route definition must not be null.");
        Store.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact]
    public async Task ImportAsync_ReturnsValidation_WhenDestinationEntryIsNull()
    {
        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "Destinations": {
                  "orders-a": null
                }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors!["Clusters['orders-cluster'].Destinations['orders-a']"]
            .Should().Equal("The destination definition must not be null.");
        Store.ChangeTracker.Entries().Should().BeEmpty();
    }

    [Fact]
    public async Task ImportAsync_ReturnsConflict_WhenOnlyRouteExists()
    {
        await SeedAsync(context => context.Routes.Add(TestData.NewRoute()));

        const string json = """
        {
          "ReverseProxy": {
            "Routes": {
              "orders-api": {
                "ClusterId": "orders-cluster",
                "Match": { "Path": "/api/orders/{**catch-all}" }
              }
            }
          }
        }
        """;

        Result<ImportResultContract> result = await ImportAsync(json);

        result.Error!.Kind.Should().Be(ErrorKind.Conflict);
        result.Error.Message.Should().Contain("routes: orders-api");
        (await Store.Routes.CountAsync()).Should().Be(1);
    }

    private ConfigurationTransferService CreateService(
        IValidator<ClusterContract>? clusterValidator = null,
        IValidator<RouteContract>? routeValidator = null) => new(
        Store,
        clusterValidator ?? new InlineValidator<ClusterContract>(),
        routeValidator ?? new InlineValidator<RouteContract>(),
        Options.Create(new JsonOptions()));

    private async Task<Result<ImportResultContract>> ImportAsync(string json)
    {
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        return await CreateService().ImportAsync(stream, CancellationToken.None);
    }
}
