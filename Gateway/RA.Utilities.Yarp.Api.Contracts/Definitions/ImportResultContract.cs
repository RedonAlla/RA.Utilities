namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// The ids of the definitions imported from a configuration file.
/// </summary>
public sealed class ImportResultContract
{
    /// <summary>
    /// The ClusterIds of the imported clusters.
    /// </summary>
    public string[] Clusters { get; init; } = [];

    /// <summary>
    /// The RouteIds of the imported routes.
    /// </summary>
    public string[] Routes { get; init; } = [];
}
