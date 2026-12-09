using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteHeaderUpdateContractValidator"/>.
/// </summary>
public sealed class RouteHeaderUpdateContractValidatorTests
{
    [Fact]
    public void DefaultMode_WithoutValues_ShouldFail()
    {
        new RouteHeaderUpdateContractValidator()
            .TestValidate(new RouteHeaderUpdateContract())
            .ShouldHaveValidationErrorFor(h => h.Values);
    }

    [Fact]
    public void DefaultMode_WithValues_ShouldPass()
    {
        var contract = new RouteHeaderUpdateContract { Values = ["tenant-a"] };

        new RouteHeaderUpdateContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExistsMode_WithoutValues_ShouldPass()
    {
        var contract = new RouteHeaderUpdateContract { Mode = HeaderMatchMode.Exists };

        new RouteHeaderUpdateContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExistsMode_WithValues_ShouldFail()
    {
        var contract = new RouteHeaderUpdateContract
        {
            Mode = HeaderMatchMode.Exists,
            Values = ["tenant-a"],
        };

        new RouteHeaderUpdateContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(h => h.Values);
    }

    [Fact]
    public void InvalidMode_ShouldFail()
    {
        var contract = new RouteHeaderUpdateContract
        {
            Mode = (HeaderMatchMode)99,
            Values = ["tenant-a"],
        };

        new RouteHeaderUpdateContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(h => h.Mode);
    }
}
