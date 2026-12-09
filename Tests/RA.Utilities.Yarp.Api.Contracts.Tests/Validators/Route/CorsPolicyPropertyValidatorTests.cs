using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="CorsPolicyPropertyValidator{T}"/>.
/// </summary>
public sealed class CorsPolicyPropertyValidatorTests
{
    [Fact]
    public async Task EmptyPolicy_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeCorsPolicyProvider(), null);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task RegisteredPolicy_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeCorsPolicyProvider("custom"), "custom");

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task MissingPolicy_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeCorsPolicyProvider(), "missing");

        result.ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage("CORS policy 'missing' not found for route 'route-1'.");
    }

    [Fact]
    public async Task ReservedPolicy_WhenRegistered_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeCorsPolicyProvider("disable"), "disable");

        result.Errors.Should().ContainSingle(error => error.ErrorMessage.Contains("conflicts"));
    }

    [Fact]
    public async Task ReservedPolicy_WhenNotRegistered_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeCorsPolicyProvider(), "disable");

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task ThrowingProvider_ShouldFailWithReason()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new ThrowingCorsPolicyProvider(), "custom");

        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage.Contains("Unable to retrieve the CORS policy"));
    }

    private static Task<TestValidationResult<TestModel>> ValidateAsync(
        Microsoft.AspNetCore.Cors.Infrastructure.ICorsPolicyProvider provider,
        string? policyName)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value)
            .SetAsyncValidator(new CorsPolicyPropertyValidator<TestModel>(provider, m => m.RouteId));

        return validator.TestValidateAsync(new TestModel { Value = policyName });
    }
}
