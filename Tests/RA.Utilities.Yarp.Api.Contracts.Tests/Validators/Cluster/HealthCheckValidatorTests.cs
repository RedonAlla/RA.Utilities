using System;
using System.Collections.Generic;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="HealthCheckValidator"/>.
/// </summary>
public sealed class HealthCheckValidatorTests
{
    [Fact]
    public void Defaults_ShouldPass()
    {
        CreateValidator().TestValidate(new HealthCheckBaseContract()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AvailableDestinationsPolicy_ShouldRejectUnregisteredPolicy()
    {
        var contract = new HealthCheckBaseContract
        {
            AvailableDestinationsPolicy = "Unknown",
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(h => h.AvailableDestinationsPolicy);
    }

    [Fact]
    public void ActiveHealthCheck_ShouldRejectNonPositiveTimeout()
    {
        var contract = new HealthCheckBaseContract
        {
            Active = new() { Timeout = TimeSpan.Zero },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Active.Timeout");
    }

    [Fact]
    public void ActiveHealthCheck_ShouldRejectUnregisteredPolicy()
    {
        var contract = new HealthCheckBaseContract
        {
            Active = new() { Policy = "Unknown" },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Active.Policy");
    }

    [Fact]
    public void PassiveHealthCheck_ShouldRejectUnregisteredPolicy()
    {
        var contract = new HealthCheckBaseContract
        {
            Passive = new() { Policy = "Unknown" },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Passive.Policy");
    }

    private static HealthCheckValidator CreateValidator() => new(
        "cluster-1",
        [HealthCheckConstants.AvailableDestinations.HealthyOrPanic],
        [HealthCheckConstants.ActivePolicy.ConsecutiveFailures],
        [HealthCheckConstants.PassivePolicy.TransportFailureRate]);
}
