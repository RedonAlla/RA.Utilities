namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes a single metadata entry of a destination.
/// </summary>
public class DestinationMetadataContract
{
    /// <summary>
    /// Metadata value.
    /// This field is required.
    /// </summary>
    public required string Value { get; set; }
}
