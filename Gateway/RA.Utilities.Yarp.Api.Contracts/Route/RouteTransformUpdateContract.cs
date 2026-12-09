namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes the new value of a single transform entry of a route.
/// </summary>
public sealed class RouteTransformUpdateContract
{
    /// <summary>
    /// Transform value, e.g. <c>/api</c>.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
