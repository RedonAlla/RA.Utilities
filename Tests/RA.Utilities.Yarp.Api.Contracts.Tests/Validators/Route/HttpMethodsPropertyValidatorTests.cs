using System.Reflection;
using FluentAssertions;
using FluentValidation;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="HttpMethodsPropertyValidator{T}"/>.
/// </summary>
public sealed class HttpMethodsPropertyValidatorTests
{
    [Fact]
    public void NullMethods_ShouldPass()
    {
        CreateValidator().TestValidate(new TestModel())
            .ShouldNotHaveValidationErrorFor(m => m.Methods);
    }

    [Fact]
    public void SupportedMethods_ShouldPass()
    {
        CreateValidator().TestValidate(new TestModel { Methods = ["GET", "POST"] })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicateMethods_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            CreateValidator().TestValidate(new TestModel { Methods = ["GET", "GET"] });

        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage.Contains("Duplicate HTTP method 'GET'"));
    }

    [Fact]
    public void UnsupportedMethod_ShouldFail()
    {
        TestValidationResult<TestModel> result =
            CreateValidator().TestValidate(new TestModel { Methods = ["FETCH"] });

        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage.Contains("Unsupported HTTP method 'FETCH'"));
    }

    [Fact]
    public void CustomValidMethods_ShouldBeRespected()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Methods)
            .SetValidator(new HttpMethodsPropertyValidator<TestModel>("route-1", ["GET"]));

        TestValidationResult<TestModel> result =
            validator.TestValidate(new TestModel { Methods = ["POST"] });

        result.Errors.Should().ContainSingle(error =>
            error.ErrorMessage.Contains("Unsupported HTTP method 'POST'"));
    }

    [Fact]
    public void Name_ShouldBeHttpMethodsValidator()
    {
        new HttpMethodsPropertyValidator<TestModel>("route-1").Name.Should().Be("HttpMethodsValidator");
    }

    [Fact]
    public void DefaultMessageTemplate_ShouldNameTheRoutePlaceholder()
    {
        MethodInfo method = typeof(HttpMethodsPropertyValidator<TestModel>)
            .GetMethod("GetDefaultMessageTemplate", BindingFlags.NonPublic | BindingFlags.Instance)!;

        string? template = (string?)method.Invoke(
            new HttpMethodsPropertyValidator<TestModel>("route-1"),
            ["HttpMethodsValidator"]);

        template.Should().Be("HTTP methods for route '{RouteId}' are invalid.");
    }

    private static InlineValidator<TestModel> CreateValidator()
    {
        var validator = new InlineValidator<TestModel>();
        validator.RuleFor(m => m.Methods).SetValidator(new HttpMethodsPropertyValidator<TestModel>("route-1"));

        return validator;
    }
}
