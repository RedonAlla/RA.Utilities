using FluentValidation;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http.Timeouts;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="TimeoutPolicyNamePropertyValidator{T}"/>.
/// </summary>
public sealed class TimeoutPolicyNamePropertyValidatorTests
{
    [Fact]
    public void NullPolicy_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel())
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
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel { Value = "missing" })
            .ShouldHaveValidationErrorFor(m => m.Value);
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
        CreateValidator(CreateOptions("custom", "disable"))
            .TestValidate(new TestModel { Value = "disable" })
            .ShouldHaveValidationErrorFor(m => m.Value);
    }

    private static RequestTimeoutOptions CreateOptions(params string[] policyNames)
    {
        var options = new RequestTimeoutOptions();

        foreach (string name in policyNames)
            options.Policies[name] = new RequestTimeoutPolicy();

        return options;
    }

    private static InlineValidator<TestModel> CreateValidator(RequestTimeoutOptions options)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value)
            .SetValidator(new TimeoutPolicyNamePropertyValidator<TestModel>(
                m => m.RouteId,
                new TestOptionsMonitor<RequestTimeoutOptions>(options)));

        return validator;
    }
}
