namespace RA.Utilities.Yarp.Api.Contracts.Topology;

/// <summary>
/// A cluster entry in the topology with its destinations.
/// </summary>
public sealed class TopologyClusterContract
{
    /// <summary>
    /// The Id for this cluster. This needs to be globally unique.
    /// </summary>
    public string? ClusterId { get; init; }

    /// <summary>
    /// The destinations associated with this cluster, ordered by Name.
    /// </summary>
    public TopologyDestinationContract[] Destinations { get; init; } = [];
}
