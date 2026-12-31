using System;
using FluentValidation;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.RateLimiting;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RateLimiterPolicyPropertyValidator{T}"/>.
/// </summary>
public sealed class RateLimiterPolicyPropertyValidatorTests
{
    [Fact]
    public void NullPolicy_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyPolicy_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel { Value = "" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void RegisteredPolicy_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel { Value = "custom" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MissingPolicy_ShouldFail()
    {
        CreateValidator(CreateOptions("custom"))
            .TestValidate(new TestModel { Value = "missing" })
            .ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage("RateLimiter policy 'missing' not found for route 'route-1'.");
    }

    [Fact]
    public void RegisteredPolicy_WithDifferentCase_ShouldFail()
    {
        CreateValidator(CreateOptions("custom"))
            .TestValidate(new TestModel { Value = "CUSTOM" })
            .ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage("RateLimiter policy 'CUSTOM' not found for route 'route-1'.");
    }

    [Fact]
    public void ReservedPolicy_WhenNotRegistered_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel { Value = "disable" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ReservedPolicy_WhenRegistered_ShouldFail()
    {
        CreateValidator(CreateOptions("custom", "Default"))
            .TestValidate(new TestModel { Value = "Default" })
            .ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage(
                "The application has registered a RateLimiter policy named 'Default' " +
                "that conflicts with the reserved RateLimiter policy name used on this route. " +
                "The registered policy name needs to be changed for this route to function.");
    }

    private static RateLimiterOptions CreateOptions(params string[] policyNames)
    {
        var options = new RateLimiterOptions();

        foreach (string name in policyNames)
        {
            options.AddFixedWindowLimiter(name, limiter =>
            {
                limiter.PermitLimit = 1;
                limiter.Window = TimeSpan.FromSeconds(1);
            });
        }

        return options;
    }

    private static InlineValidator<TestModel> CreateValidator(RateLimiterOptions options)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value)
            .SetValidator(new RateLimiterPolicyPropertyValidator<TestModel>(
                m => m.RouteId,
                new TestOptionsMonitor<RateLimiterOptions>(options)));

        return validator;
    }
}
