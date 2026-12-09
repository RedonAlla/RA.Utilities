using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="AuthorizationPolicyPropertyValidator{T}"/>.
/// </summary>
public sealed class AuthorizationPolicyPropertyValidatorTests
{
    [Fact]
    public async Task EmptyPolicy_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeAuthorizationPolicyProvider(), null);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task RegisteredPolicy_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeAuthorizationPolicyProvider("custom"), "custom");

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task MissingPolicy_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeAuthorizationPolicyProvider(), "missing");

        result.ShouldHaveValidationErrorFor(m => m.Value)
            .WithErrorMessage("Authorization policy 'missing' not found for route 'route-1'.");
    }

    [Fact]
    public async Task ReservedPolicy_WhenRegistered_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeAuthorizationPolicyProvider("default"), "default");

        result.Errors.Should().ContainSingle(error => error.ErrorMessage.Contains("conflicts"));
    }

    [Fact]
    public async Task ReservedPolicy_WhenNotRegistered_ShouldPass()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new FakeAuthorizationPolicyProvider(), "default");

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task ThrowingProvider_ShouldFailWithReason()
    {
        TestValidationResult<TestModel> result =
            await ValidateAsync(new ThrowingAuthorizationPolicyProvider(), "custom");

        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage.Contains("Unable to retrieve the authorization policy"));
    }

    private static Task<TestValidationResult<TestModel>> ValidateAsync(
        Microsoft.AspNetCore.Authorization.IAuthorizationPolicyProvider provider,
        string? policyName)
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value)
            .SetAsyncValidator(new AuthorizationPolicyPropertyValidator<TestModel>(provider, m => m.RouteId));

        return validator.TestValidateAsync(new TestModel { Value = policyName });
    }
}
