using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// A single arbitrary key-value pair that further describes a destination.
/// </summary>
public sealed class DestinationMetadataEntity
{
    /// <summary>
    /// Unique identifier for record in database.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The destination that owns this entry.
    /// </summary>
    public Guid DestinationId { get; set; }

    /// <summary>
    /// Metadata key.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Metadata value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// The owning destination.
    /// </summary>
    public DestinationEntity? Destination { get; set; }
}
