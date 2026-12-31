using FluentAssertions;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteQueryParametersUpdateValidator"/>.
/// </summary>
public sealed class RouteQueryParametersUpdateValidatorTests
{
    [Fact]
    public void UniqueNames_ShouldPass()
    {
        RouteQueryParameterBaseContract[] parameters =
        [
            new() { Name = "version", Values = ["1"] },
            new() { Name = "region", Values = ["eu"] },
        ];

        new RouteQueryParametersUpdateValidator().TestValidate(parameters).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicateNames_ShouldFail_CaseInsensitive()
    {
        RouteQueryParameterBaseContract[] parameters =
        [
            new() { Name = "version", Values = ["1"] },
            new() { Name = "VERSION", Values = ["2"] },
        ];

        TestValidationResult<RouteQueryParameterBaseContract[]> result =
            new RouteQueryParametersUpdateValidator().TestValidate(parameters);

        result.Errors.Should().Contain(error =>
            error.ErrorMessage.Contains("Query parameter names must be unique"));
    }

    [Fact]
    public void InvalidParameter_ShouldFail()
    {
        RouteQueryParameterBaseContract[] parameters =
        [
            new() { Name = "", Values = ["1"] },
        ];

        TestValidationResult<RouteQueryParameterBaseContract[]> result =
            new RouteQueryParametersUpdateValidator().TestValidate(parameters);

        result.ShouldHaveValidationErrorFor("parameters[0].Name");
    }
}
