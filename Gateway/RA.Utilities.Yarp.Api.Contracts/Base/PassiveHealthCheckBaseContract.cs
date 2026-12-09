using System;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Passive health check config.
/// </summary>
public class PassiveHealthCheckBaseContract
{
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
}