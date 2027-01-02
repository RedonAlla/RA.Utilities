namespace RA.Utilities.Yarp.Api.Contracts.Cluster;

/// <summary>
/// Describes the metadata entries to add to or update on a cluster.
/// </summary>
public sealed class ClusterMetadataMergeContract
{
    /// <summary>
    /// The metadata entries to add or update.
    /// This field is required.
    /// </summary>
    public required ClusterMetadataEntryContract[] Entries { get; init; }
}
