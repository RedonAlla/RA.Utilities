using System;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class HealthCheckMappings
{
    public static HealthCheckEntity ToEntity(HealthCheckBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        AvailableDestinationsPolicy = request.AvailableDestinationsPolicy,
        Passive = request.Passive is null ? null : ToPassiveHealthCheck(request.Passive),
        Active = request.Active is null ? null : ToActiveHealthCheck(request.Active),
    };

    public static PassiveHealthCheckEntity ToPassiveHealthCheck(PassiveHealthCheckBaseContract request) => new()
    {
        Enabled = request.Enabled,
        Policy = request.Policy,
        ReactivationPeriod = request.ReactivationPeriod,
    };

    public static ActiveHealthCheckEntity ToActiveHealthCheck(ActiveHealthCheckBaseContract request) => new()
    {
        Enabled = request.Enabled,
        Interval = request.Interval,
        Timeout = request.Timeout,
        Policy = request.Policy,
        Path = request.Path,
        Query = request.Query,
    };

    public static HealthCheckBaseContract ToContract(HealthCheckEntity healthCheck) => new()
    {
        AvailableDestinationsPolicy = healthCheck.AvailableDestinationsPolicy
            ?? HealthCheckConstants.AvailableDestinations.HealthyOrPanic,
        Active = healthCheck.Active is null ? null : ToActiveHealthCheck(healthCheck.Active),
        Passive = healthCheck.Passive is null ? null : ToPassiveHealthCheck(healthCheck.Passive),
    };

    private static ActiveHealthCheckBaseContract ToActiveHealthCheck(ActiveHealthCheckEntity active) => new()
    {
        Enabled = active.Enabled,
        Interval = active.Interval,
        Timeout = active.Timeout,
        Policy = active.Policy ?? HealthCheckConstants.ActivePolicy.ConsecutiveFailures,
        Path = active.Path,
        Query = active.Query,
    };

    private static PassiveHealthCheckBaseContract ToPassiveHealthCheck(PassiveHealthCheckEntity passive) => new()
    {
        Enabled = passive.Enabled,
        Policy = passive.Policy,
        ReactivationPeriod = passive.ReactivationPeriod,
    };

    public static HealthCheckEntity ToEntity(HealthCheckBaseContract request, HealthCheckEntity healthCheck)
    {
        healthCheck.AvailableDestinationsPolicy = request.AvailableDestinationsPolicy;
        healthCheck.Passive = request.Passive is null
            ? null
            : ToPassiveHealthCheck(request.Passive);
        healthCheck.Active = request.Active is null
            ? null
            : ToActiveHealthCheck(request.Active);

        return healthCheck;
    }
}
