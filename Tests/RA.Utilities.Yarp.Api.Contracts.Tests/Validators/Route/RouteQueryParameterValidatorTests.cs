using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteQueryParameterValidator"/>.
/// </summary>
public sealed class RouteQueryParameterValidatorTests
{
    [Fact]
    public void ValidParameter_ShouldPass()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "version",
            Values = ["v1"],
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Name_ShouldBeRequired()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "",
            Values = ["v1"],
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Name);
    }

    [Fact]
    public void DefaultMode_WithoutValues_ShouldFail()
    {
        var parameter = new RouteQueryParameterBaseContract { Name = "version" };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Values);
    }

    [Fact]
    public void DefaultMode_WithEmptyValues_ShouldFail()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "version",
            Values = [],
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Values);
    }

    [Fact]
    public void ExistsMode_WithoutValues_ShouldPass()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "version",
            Mode = QueryParameterMatchMode.Exists,
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExistsMode_WithValues_ShouldFail()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "version",
            Mode = QueryParameterMatchMode.Exists,
            Values = ["v1"],
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Values);
    }

    [Fact]
    public void InvalidMode_ShouldFail()
    {
        var parameter = new RouteQueryParameterBaseContract
        {
            Name = "version",
            Mode = (QueryParameterMatchMode)99,
            Values = ["v1"],
        };

        new RouteQueryParameterValidator("route-1")
            .TestValidate(parameter)
            .ShouldHaveValidationErrorFor(p => p.Mode);
    }
}
