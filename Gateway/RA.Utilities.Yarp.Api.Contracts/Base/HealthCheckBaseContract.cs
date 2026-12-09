using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// All health check config.
/// </summary>
public class HealthCheckBaseContract
{
    /// <summary>
    /// Passive health check config.
    /// </summary>
    public PassiveHealthCheckBaseContract? Passive { get; set; }

    /// <summary>
    /// Active health check config.
    /// </summary>
    public ActiveHealthCheckBaseContract? Active { get; set; }

    /// <summary>
    /// Available destinations policy.
    /// </summary>
    public string AvailableDestinationsPolicy { get; set; } = HealthCheckConstants.AvailableDestinations.HealthyOrPanic;
}