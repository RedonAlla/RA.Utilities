using System.Collections.Generic;
using RA.Utilities.Yarp.Api.Contracts.Base;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// A cluster entry of a YARP JSON configuration file.
/// The ClusterId is the key of the 'Clusters' map, so it is not part of this contract.
/// </summary>
public sealed class ClusterImportContract
{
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
    /// The destinations associated with this cluster, keyed by destination name.
    /// </summary>
    public Dictionary<string, DestinationImportContract>? Destinations { get; init; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this cluster.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; init; }
}
