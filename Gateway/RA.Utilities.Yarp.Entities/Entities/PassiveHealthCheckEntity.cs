using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Passive health check config.
/// </summary>
public sealed class PassiveHealthCheckEntity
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
    /// Whether passive health checks are enabled.
    /// </summary>
    public bool? Enabled { get; set; }

    /// <summary>
    /// Passive health check policy.
    /// </summary>
    public string? Policy { get; set; }

    /// <summary>
    /// Destination reactivation period after which an unhealthy destination reverts back to <see cref="DestinationHealth.Unknown"/>.
    /// </summary>
    public TimeSpan? ReactivationPeriod { get; set; }

    /// <summary>
    /// Parent health check config.
    /// </summary>
    public HealthCheckEntity? HealthCheck { get; set; }
}
