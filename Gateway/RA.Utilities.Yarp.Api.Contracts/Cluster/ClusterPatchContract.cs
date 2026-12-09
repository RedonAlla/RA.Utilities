namespace RA.Utilities.Yarp.Api.Contracts.Cluster;

/// <summary>
/// Partially updates a cluster: renames it and changes its load balancing policy.
/// </summary>
public sealed class ClusterPatchContract
{
    /// <summary>
    /// The new Id for the cluster. Renames the cluster when it differs from the current Id.
    /// </summary>
    public required string ClusterId { get; init; }

    /// <summary>
    /// Load balancing policy. Falls back to the default policy when omitted.
    /// </summary>
    public string? LoadBalancingPolicy { get; init; }
}
