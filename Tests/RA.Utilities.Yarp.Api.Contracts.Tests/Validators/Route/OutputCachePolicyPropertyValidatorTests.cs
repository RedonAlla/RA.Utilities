using FluentValidation;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.OutputCaching;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="OutputCachePolicyPropertyValidator{T}"/>.
/// </summary>
public sealed class OutputCachePolicyPropertyValidatorTests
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
    public void RegisteredPolicy_WithDifferentCase_ShouldPass()
    {
        CreateValidator(CreateOptions("custom")).TestValidate(new TestModel { Value = "CUSTOM" })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MissingPolicy_ShouldFail()
    {
        CreateValidator(CreateOptions("custom"))
            .TestValidate(new TestModel { Value = "missing" })
            .ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage("OutputCache policy 'missing' not found for route 'route-1'.");
    }

    private static OutputCacheOptions CreateOptions(params string[] policyNames)
    {
        var options = new OutputCacheOptions();

        foreach (string name in policyNames)
            options.AddPolicy(name, new FakeOutputCachePolicy());

        return options;
    }

    private static InlineValidator<TestModel> CreateValidator(OutputCacheOptions options)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value)
            .SetValidator(new OutputCachePolicyPropertyValidator<TestModel>(
                m => m.RouteId,
                new TestOptionsMonitor<OutputCacheOptions>(options)));

        return validator;
    }
}
