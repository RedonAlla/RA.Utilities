using System;
using System.Collections.Generic;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// A cluster is a group of equivalent endpoints and associated policies.
/// </summary>
public sealed class ClusterEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The Id for this cluster. This needs to be globally unique.
    /// This field is required.
    /// </summary>
    public string ClusterId { get; set; } = string.Empty;

    /// <summary>
    /// Load balancing policy.
    /// </summary>
    public string? LoadBalancingPolicy { get; set; }

    /// <summary>
    /// Session affinity config.
    /// </summary>
    public SessionAffinityEntity? SessionAffinity { get; set; }

    /// <summary>
    /// Health checking config.
    /// </summary>
    public HealthCheckEntity? HealthCheck { get; set; }

    /// <summary>
    /// Config for the HTTP client that is used to call destinations in this cluster.
    /// </summary>
    public HttpClientEntity? HttpClient { get; set; }

    /// <summary>
    /// Config for outgoing HTTP requests.
    /// </summary>
    public ForwarderRequestEntity? HttpRequest { get; set; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this cluster.
    /// </summary>
    public List<ClusterMetadataEntity> Metadata { get; set; } = [];

    /// <summary>
    /// The set of destinations associated with this cluster.
    /// </summary>
    public List<DestinationEntity> Destinations { get; set; } = [];

    /// <summary>
    /// The set of routes that proxy to this cluster.
    /// </summary>
    public List<RouteEntity> Routes { get; set; } = [];
}
