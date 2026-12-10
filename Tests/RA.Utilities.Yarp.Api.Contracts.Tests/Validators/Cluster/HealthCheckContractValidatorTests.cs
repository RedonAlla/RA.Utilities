using System;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="HealthCheckContractValidator"/>.
/// </summary>
public sealed class HealthCheckContractValidatorTests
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
    public void ActiveHealthCheck_ShouldPass_WithRegisteredPolicyAndValidValues()
    {
        var contract = new HealthCheckBaseContract
        {
            Active = new()
            {
                Policy = HealthCheckConstants.ActivePolicy.ConsecutiveFailures,
                Interval = TimeSpan.FromSeconds(5),
                Timeout = TimeSpan.FromSeconds(2),
                Path = "/health",
                Query = "?probe=1",
            },
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ActiveHealthCheck_ShouldRejectNonPositiveInterval()
    {
        var contract = new HealthCheckBaseContract
        {
            Active = new() { Interval = TimeSpan.Zero },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Active.Interval");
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
    public void ActiveHealthCheck_WithUnsetOptionalValues_ShouldPass()
    {
        var contract = new HealthCheckBaseContract { Active = new() };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ActiveHealthCheck_ShouldRejectQueryWithoutQuestionMark()
    {
        var contract = new HealthCheckBaseContract
        {
            Active = new() { Query = "probe=1" },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Active.Query");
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

    [Fact]
    public void PassiveHealthCheck_ShouldRejectNonPositiveReactivationPeriod()
    {
        var contract = new HealthCheckBaseContract
        {
            Passive = new()
            {
                Policy = HealthCheckConstants.PassivePolicy.TransportFailureRate,
                ReactivationPeriod = TimeSpan.FromSeconds(-1),
            },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Passive.ReactivationPeriod");
    }

    [Fact]
    public void PassiveHealthCheck_ShouldRejectZeroReactivationPeriod()
    {
        var contract = new HealthCheckBaseContract
        {
            Passive = new() { ReactivationPeriod = TimeSpan.Zero },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Passive.ReactivationPeriod");
    }

    [Fact]
    public void PassiveHealthCheck_WithDefaultPolicyAndPositiveReactivationPeriod_ShouldPass()
    {
        var contract = new HealthCheckBaseContract
        {
            Passive = new() { ReactivationPeriod = TimeSpan.FromSeconds(5) },
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    private static HealthCheckContractValidator CreateValidator() => new(
        [new FakeAvailableDestinationsPolicy(HealthCheckConstants.AvailableDestinations.HealthyOrPanic)],
        [new FakeActiveHealthCheckPolicy(HealthCheckConstants.ActivePolicy.ConsecutiveFailures)],
        [new FakePassiveHealthCheckPolicy(HealthCheckConstants.PassivePolicy.TransportFailureRate)]);
}
