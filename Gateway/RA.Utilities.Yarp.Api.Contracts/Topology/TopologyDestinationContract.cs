namespace RA.Utilities.Yarp.Api.Contracts.Topology;

/// <summary>
/// A destination entry in the topology.
/// </summary>
public sealed class TopologyDestinationContract
{
    /// <summary>
    /// The name of this destination. Unique within its cluster.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Address of this destination. E.g. <c>https://127.0.0.1:123/abcd1234/</c>.
    /// </summary>
    public required string Address { get; init; }
}
