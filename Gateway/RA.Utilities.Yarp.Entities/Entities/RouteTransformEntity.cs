using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// A single key-value pair of a route transform. Pairs sharing a <see cref="Position"/>
/// belong to the same transform dictionary in the route's transform list.
/// </summary>
public sealed class RouteTransformEntity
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
    /// Zero-based index of the transform dictionary in the route's transform list.
    /// </summary>
    public int Position { get; set; }

    /// <summary>
    /// Transform key, e.g. <c>PathRemovePrefix</c>.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Transform value, e.g. <c>/api</c>.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// The owning route.
    /// </summary>
    public RouteEntity? Route { get; set; }
}
