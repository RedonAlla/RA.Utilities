using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Topology;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Topology;

/// <summary>
/// Tests for the read-only topology contracts.
/// </summary>
public sealed class TopologyContractTests
{
    /// <summary>
    /// Verifies that the route-to-cluster-to-destination graph round-trips.
    /// </summary>
    [Fact]
    public void TopologyContract_ShouldRoundTrip()
    {
        TopologyDestinationContract[] destinations =
        [
            new() { Name = "a", Address = "http://a" },
        ];
        TopologyClusterContract[] clusters =
        [
            new() { ClusterId = "cluster-1", Destinations = destinations },
        ];
        TopologyRouteContract[] routes =
        [
            new() { RouteId = "route-1", ClusterId = "cluster-1" },
        ];

        var topology = new TopologyContract { Routes = routes, Clusters = clusters };

        topology.Routes.Should().BeSameAs(routes);
        topology.Clusters.Should().BeSameAs(clusters);
        clusters[0].ClusterId.Should().Be("cluster-1");
        clusters[0].Destinations.Should().BeSameAs(destinations);
        routes[0].RouteId.Should().Be("route-1");
        routes[0].ClusterId.Should().Be("cluster-1");
        destinations[0].Name.Should().Be("a");
        destinations[0].Address.Should().Be("http://a");
    }

    /// <summary>
    /// Verifies that the collections default to empty arrays.
    /// </summary>
    [Fact]
    public void TopologyContract_Collections_ShouldDefaultToEmptyArrays()
    {
        var topology = new TopologyContract();
        var cluster = new TopologyClusterContract();

        topology.Routes.Should().BeEmpty();
        topology.Clusters.Should().BeEmpty();
        cluster.Destinations.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that the destination name and address are required.
    /// </summary>
    [Fact]
    public void TopologyDestinationContract_Properties_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<TopologyDestinationContract>(
            nameof(TopologyDestinationContract.Name));
        ContractAssertions.AssertRequired<TopologyDestinationContract>(
            nameof(TopologyDestinationContract.Address));
    }
}
