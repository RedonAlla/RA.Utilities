using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Active health check config.
/// </summary>
public sealed class ActiveHealthCheckEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the parent health check configuration.
    /// </summary>
    public Guid HealthCheckId { get; set; }

    /// <summary>
    /// Whether active health checks are enabled.
    /// </summary>
    public bool? Enabled { get; set; }

    /// <summary>
    /// Health probe interval.
    /// </summary>
    public TimeSpan? Interval { get; set; }

    /// <summary>
    /// Health probe timeout, after which a destination is considered unhealthy.
    /// </summary>
    public TimeSpan? Timeout { get; set; }

    /// <summary>
    /// Active health check policy.
    /// </summary>
    public string? Policy { get; set; }

    /// <summary>
    /// HTTP health check endpoint path.
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// Query string to append to the probe, including the leading '?'.
    /// </summary>
    public string? Query { get; set; }

    /// <summary>
    /// Parent health check config.
    /// </summary>
    public HealthCheckEntity? HealthCheck { get; set; }
}
