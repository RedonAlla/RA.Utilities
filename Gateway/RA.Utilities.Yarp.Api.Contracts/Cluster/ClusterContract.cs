using System.Collections.Generic;
using RA.Utilities.Yarp.Api.Contracts.Base;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Cluster;

/// <summary>
/// Clusters tell the proxy where and how to forward requests.
/// A cluster is a group of equivalent endpoints and associated policies.
/// </summary>
public sealed class ClusterContract
{
    /// <summary>
    /// The Id for this cluster. This needs to be globally unique.
    /// </summary>
    public string? ClusterId { get; init; }

    /// <summary>
    /// Load balancing policy.
    /// </summary>
    public string? LoadBalancingPolicy { get; init; } = LoadBalancingPolicies.PowerOfTwoChoices;

    /// <summary>
    /// Session affinity config.
    /// </summary>
    public SessionAffinityBaseContract? SessionAffinity { get; init; }

    /// <summary>
    /// Health checking config.
    /// </summary>
    public HealthCheckBaseContract? HealthCheck { get; init; }

    /// <summary>
    /// Config for the HTTP client that is used to call destinations in this cluster.
    /// </summary>
    public HttpClientBaseContract? HttpClient { get; init; }

    /// <summary>
    /// Config for outgoing HTTP requests.
    /// </summary>
    public ForwarderRequestBaseContract? HttpRequest { get; init; }

    /// <summary>
    /// The set of destinations associated with this cluster.
    /// </summary>
    public DestinationBaseContract[]? Destinations { get; init; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this cluster.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; init; }
}
