using FluentValidation;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RoutePathPropertyValidator{T}"/>.
/// </summary>
public sealed class RoutePathPropertyValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("/")]
    [InlineData("/api")]
    [InlineData("/api/orders/{id:int}")]
    [InlineData("/api/{**catch-all}")]
    public void ValidPath_ShouldPass(string? path)
    {
        CreateValidator().TestValidate(new TestModel { Value = path })
            .ShouldNotHaveValidationErrorFor(m => m.Value);
    }

    [Theory]
    [InlineData("/api/{id")]
    public void InvalidPath_ShouldFail(string path)
    {
        CreateValidator().TestValidate(new TestModel { Value = path })
            .ShouldHaveValidationErrorFor(m => m.Value);
    }

    private static InlineValidator<TestModel> CreateValidator()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Value).SetValidator(new RoutePathPropertyValidator<TestModel>("route-1"));

        return validator;
    }
}
