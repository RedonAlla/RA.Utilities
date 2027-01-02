namespace RA.Utilities.Yarp.Api.Contracts.Cluster;

/// <summary>
/// Describes a single cluster metadata entry, including its key.
/// </summary>
public class ClusterMetadataEntryContract
{
    /// <summary>
    /// Metadata key.
    /// This field is required.
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// Metadata value.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
