namespace RA.Utilities.Yarp.Api.Contracts.Topology;

/// <summary>
/// The route-to-cluster-to-destination topology of the proxy configuration.
/// Contains only the identifiers and links needed to render the configuration map.
/// </summary>
public sealed class TopologyContract
{
    /// <summary>
    /// Every route, ordered by RouteId, with the ClusterId of the cluster it forwards to.
    /// </summary>
    public TopologyRouteContract[] Routes { get; init; } = [];

    /// <summary>
    /// Every cluster, ordered by ClusterId, with its destinations.
    /// </summary>
    public TopologyClusterContract[] Clusters { get; init; } = [];
}
