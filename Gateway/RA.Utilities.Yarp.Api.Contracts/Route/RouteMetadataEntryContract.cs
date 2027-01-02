namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes a single route metadata entry, including its key.
/// </summary>
public class RouteMetadataEntryContract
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
