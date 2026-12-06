using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// A single arbitrary key-value pair that further describes a route.
/// </summary>
public sealed class RouteMetadataEntity
{
    /// <summary>
    /// Unique identifier for record in database.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The route that owns this entry.
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// Metadata key.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Metadata value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// The owning route.
    /// </summary>
    public RouteEntity? Route { get; set; }
}
