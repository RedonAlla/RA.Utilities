using System;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="SessionAffinityContractValidator"/>.
/// </summary>
public sealed class SessionAffinityContractValidatorTests
{
    [Fact]
    public void ValidContract_ShouldPass()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            Policy = "Cookie",
            FailurePolicy = "Redistribute",
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void NullFailurePolicy_ShouldFallBackToRedistribute()
    {
        var contract = new SessionAffinityBaseContract { AffinityKeyName = "affinity" };

        CreateValidator().TestValidate(contract)
            .ShouldNotHaveValidationErrorFor(a => a.FailurePolicy);
    }

    [Fact]
    public void UnregisteredFailurePolicy_ShouldFail()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            FailurePolicy = "Unknown",
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(a => a.FailurePolicy);
    }

    [Fact]
    public void AffinityKeyName_ShouldBeRequired()
    {
        var contract = new SessionAffinityBaseContract { AffinityKeyName = "" };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor(a => a.AffinityKeyName);
    }

    [Fact]
    public void AffinityKeyName_ShouldRequireMinimumLength()
    {
        CreateValidator().TestValidate(new SessionAffinityBaseContract { AffinityKeyName = "ab" })
            .ShouldHaveValidationErrorFor(a => a.AffinityKeyName)
            .WithErrorMessage("Affinity key at minimum 3 characters long.");

        CreateValidator().TestValidate(new SessionAffinityBaseContract { AffinityKeyName = "abc" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CookieExpiration_ShouldBePositive()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            Cookie = new() { Expiration = TimeSpan.Zero },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Cookie.Expiration");
    }

    [Fact]
    public void CookieMaxAge_ShouldBePositive()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            Cookie = new() { MaxAge = TimeSpan.FromSeconds(-1) },
        };

        CreateValidator().TestValidate(contract)
            .ShouldHaveValidationErrorFor("Cookie.MaxAge");
    }

    [Fact]
    public void Cookie_WithUnsetDurations_ShouldPass()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            Cookie = new(),
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Cookie_WithPositiveDurations_ShouldPass()
    {
        var contract = new SessionAffinityBaseContract
        {
            AffinityKeyName = "affinity",
            Cookie = new() { Expiration = TimeSpan.FromMinutes(5), MaxAge = TimeSpan.FromMinutes(5) },
        };

        CreateValidator().TestValidate(contract).ShouldNotHaveAnyValidationErrors();
    }

    private static SessionAffinityContractValidator CreateValidator() =>
        new([new FakeAffinityFailurePolicy("Redistribute")]);
}
