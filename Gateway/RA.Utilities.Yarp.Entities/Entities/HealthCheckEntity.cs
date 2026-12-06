using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// All health check config.
/// </summary>
public sealed class HealthCheckEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the parent cluster.
    /// </summary>
    public Guid ClusterId { get; set; }

    /// <summary>
    /// Passive health check config.
    /// </summary>
    public PassiveHealthCheckEntity? Passive { get; set; }

    /// <summary>
    /// Active health check config.
    /// </summary>
    public ActiveHealthCheckEntity? Active { get; set; }

    /// <summary>
    /// Available destinations policy.
    /// </summary>
    public string? AvailableDestinationsPolicy { get; set; }

    /// <summary>
    /// Parent cluster.
    /// </summary>
    public ClusterEntity? Cluster { get; set; }
}
