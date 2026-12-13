using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Topology;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Topology;

namespace RA.Utilities.Yarp.UI.Services.Tests.Topology;

public sealed class TopologyServiceTests : YarpServiceTestBase
{
    [Fact]
    public async Task GetAsync_ReturnsEmptyGraph()
    {
        Result<TopologyContract> result = await new TopologyService(Store)
            .GetAsync(CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Routes.Should().BeEmpty();
        result.Value.Clusters.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAsync_ReturnsRoutesAndSortedClustersWithDestinations()
    {
        ClusterEntity beta = TestData.NewCluster("beta-cluster");
        beta.Destinations.Add(TestData.NewDestination("beta-b", beta.Id));
        beta.Destinations.Add(TestData.NewDestination("beta-a", beta.Id));

        ClusterEntity alpha = TestData.NewCluster("alpha-cluster");
        alpha.Destinations.Add(TestData.NewDestination("alpha-a", alpha.Id));

        RouteEntity routeB = TestData.NewRoute("route-b", beta);
        RouteEntity routeA = TestData.NewRoute("route-a", alpha);
        RouteEntity routeC = TestData.NewRoute("route-c");

        await SeedAsync(context =>
        {
            context.Clusters.AddRange(alpha, beta);
            context.Routes.AddRange(routeA, routeB, routeC);
        });

        Result<TopologyContract> result = await new TopologyService(Store)
            .GetAsync(CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Routes.Should().HaveCount(3);
        result.Value.Routes[0].RouteId.Should().Be("route-a");
        result.Value.Routes[0].ClusterId.Should().Be("alpha-cluster");
        result.Value.Routes[1].RouteId.Should().Be("route-b");
        result.Value.Routes[1].ClusterId.Should().Be("beta-cluster");
        result.Value.Routes[2].RouteId.Should().Be("route-c");
        result.Value.Routes[2].ClusterId.Should().BeNull();

        result.Value.Clusters.Should().HaveCount(2);
        result.Value.Clusters[0].ClusterId.Should().Be("alpha-cluster");
        result.Value.Clusters[1].ClusterId.Should().Be("beta-cluster");
        result.Value.Clusters[1].Destinations.Should().HaveCount(2);
        result.Value.Clusters[1].Destinations[0].Name.Should().Be("beta-a");
        result.Value.Clusters[1].Destinations[1].Name.Should().Be("beta-b");
    }
}
