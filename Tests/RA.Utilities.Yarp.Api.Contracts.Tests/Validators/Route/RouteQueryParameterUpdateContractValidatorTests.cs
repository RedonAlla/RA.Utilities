using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteQueryParameterUpdateContractValidator"/>.
/// </summary>
public sealed class RouteQueryParameterUpdateContractValidatorTests
{
    [Fact]
    public void ValidParameter_ShouldPass()
    {
        var parameter = new RouteQueryParameterUpdateContract { Values = ["v1"] };

        new RouteQueryParameterUpdateContractValidator()
            .TestValidate(parameter)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DefaultMode_WithoutValues_ShouldFail()
    {
        new RouteQueryParameterUpdateContractValidator()
            .TestValidate(new RouteQueryParameterUpdateContract())
            .ShouldHaveValidationErrorFor(p => p.Values);
    }

    [Fact]
    public void ExistsMode_WithoutValues_ShouldPass()
    {
        var parameter = new RouteQueryParameterUpdateContract
        {
            Mode = QueryParameterMatchMode.Exists,
        };

        new RouteQueryParameterUpdateContractValidator()
            .TestValidate(parameter)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExistsMode_WithValues_ShouldFail()
    {
        var parameter = new RouteQueryParameterUpdateContract
        {
            Mode = QueryParameterMatchMode.Exists,
            Values = ["v1"],
        };

        new RouteQueryParameterUpdateContractValidator()
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Values);
    }

    [Fact]
    public void InvalidMode_ShouldFail()
    {
        var parameter = new RouteQueryParameterUpdateContract
        {
            Mode = (QueryParameterMatchMode)99,
            Values = ["v1"],
        };

        new RouteQueryParameterUpdateContractValidator()
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Mode);
    }
}
