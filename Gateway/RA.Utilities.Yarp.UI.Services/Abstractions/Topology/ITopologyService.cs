using System;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Topology;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Topology;

/// <summary>
/// Provides access to the YARP topology.
/// </summary>
public interface ITopologyService
{
    /// <summary>
    /// Gets the current YARP topology.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The topology result.</returns>
    Task<Result<TopologyContract>> GetAsync(CancellationToken cancellationToken);
}
