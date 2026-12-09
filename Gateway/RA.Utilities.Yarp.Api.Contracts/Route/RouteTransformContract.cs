namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes a single transform entry of a route.
/// Entries sharing the same <see cref="Position"/> belong to the same transform dictionary.
/// </summary>
public sealed class RouteTransformContract
{
    /// <summary>
    /// Zero-based index of the transform dictionary in the route's transform list.
    /// This field is required.
    /// </summary>
    public int Position { get; init; }

    /// <summary>
    /// Transform key, e.g. <c>PathRemovePrefix</c>.
    /// This field is required.
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// Transform value, e.g. <c>/api</c>.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
