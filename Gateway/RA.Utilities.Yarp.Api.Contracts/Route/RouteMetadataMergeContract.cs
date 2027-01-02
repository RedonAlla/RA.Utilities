namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes the metadata entries to add to or update on a route.
/// </summary>
public sealed class RouteMetadataMergeContract
{
    /// <summary>
    /// The metadata entries to add or update.
    /// This field is required.
    /// </summary>
    public required RouteMetadataEntryContract[] Entries { get; init; }
}
