namespace RA.Utilities.Yarp.Api.Contracts.Topology;

/// <summary>
/// A route entry in the topology, linking the route to the cluster it forwards to.
/// </summary>
public sealed class TopologyRouteContract
{
    /// <summary>
    /// Globally unique identifier of the route.
    /// </summary>
    public string? RouteId { get; init; }

    /// <summary>
    /// The ClusterId of the cluster that requests matching this route are proxied to.
    /// Null when the route is not assigned to any cluster.
    /// </summary>
    public string? ClusterId { get; init; }
}
