using FluentValidation;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="HostNamePropertyValidator{T}"/>.
/// </summary>
public sealed class HostNamePropertyValidatorTests
{
    [Theory]
    [InlineData("example.com")]
    [InlineData("*.example.com")]
    [InlineData("example.com:8080")]
    [InlineData("[::1]")]
    public void ValidHost_ShouldPass(string host)
    {
        CreateValidator().TestValidate(new TestModel { Value = host })
            .ShouldNotHaveValidationErrorFor(m => m.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("https://example.com")]
    [InlineData("example.com/path")]
    [InlineData("exa mple.com")]
    [InlineData("xn--bcher-kva.example")]
    public void InvalidHost_ShouldFail(string host)
    {
        CreateValidator().TestValidate(new TestModel { Value = host })
            .ShouldHaveValidationErrorFor(m => m.Value);
    }

    private static InlineValidator<TestModel> CreateValidator()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value).SetValidator(new HostNamePropertyValidator<TestModel>("route-1"));

        return validator;
    }
}
