namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes a single metadata entry of a route.
/// </summary>
public class RouteMetadataContract
{
    /// <summary>
    /// Metadata value.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
