namespace RA.Utilities.Yarp.Api.Contracts.Cluster;

/// <summary>
/// Describes a single metadata entry of a cluster.
/// </summary>
public class ClusterMetadataContract
{
    /// <summary>
    /// Metadata value.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
