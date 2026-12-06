using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// A single arbitrary key-value pair that further describes a cluster.
/// </summary>
public sealed class ClusterMetadataEntity
{
    /// <summary>
    /// Unique identifier for record in database.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The cluster that owns this entry.
    /// </summary>
    public Guid ClusterId { get; set; }

    /// <summary>
    /// Metadata key.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Metadata value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// The owning cluster.
    /// </summary>
    public ClusterEntity? Cluster { get; set; }
}
