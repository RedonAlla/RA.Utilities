using System.Collections.Generic;
using RA.Utilities.Yarp.Api.Contracts.Definitions;

namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// The 'ReverseProxy' section of a YARP JSON configuration file.
/// Routes and clusters are maps keyed by their id.
/// </summary>
public sealed class ReverseProxySectionContract
{
    /// <summary>
    /// Route definitions keyed by RouteId.
    /// </summary>
    public Dictionary<string, RouteImportContract>? Routes { get; init; }

    /// <summary>
    /// Cluster definitions keyed by ClusterId.
    /// </summary>
    public Dictionary<string, ClusterImportContract>? Clusters { get; init; }
}
