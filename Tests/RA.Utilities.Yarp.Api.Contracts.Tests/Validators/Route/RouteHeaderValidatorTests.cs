using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteHeaderValidator"/>.
/// </summary>
public sealed class RouteHeaderValidatorTests
{
    [Fact]
    public void ValidHeader_ShouldPass()
    {
        var header = new RouteHeaderBaseContract
        {
            Name = "X-Tenant",
            Values = ["tenant-a"],
        };

        new RouteHeaderValidator().TestValidate(header).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    public void Name_ShouldBeBounded(string name)
    {
        var header = new RouteHeaderBaseContract
        {
            Name = name,
            Values = ["tenant-a"],
        };

        new RouteHeaderValidator().TestValidate(header)
            .ShouldHaveValidationErrorFor(h => h.Name);
    }

    [Fact]
    public void DefaultMode_WithoutValues_ShouldFail()
    {
        var header = new RouteHeaderBaseContract { Name = "X-Tenant" };

        new RouteHeaderValidator().TestValidate(header)
            .ShouldHaveValidationErrorFor(h => h.Values);
    }

    [Fact]
    public void ExistsMode_WithoutValues_ShouldPass()
    {
        var header = new RouteHeaderBaseContract
        {
            Name = "X-Tenant",
            Mode = HeaderMatchMode.Exists,
        };

        new RouteHeaderValidator().TestValidate(header)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExistsMode_WithValues_ShouldFail()
    {
        var header = new RouteHeaderBaseContract
        {
            Name = "X-Tenant",
            Mode = HeaderMatchMode.Exists,
            Values = ["tenant-a"],
        };

        new RouteHeaderValidator().TestValidate(header)
            .ShouldHaveValidationErrorFor(h => h.Values);
    }

    [Fact]
    public void InvalidMode_ShouldFail()
    {
        var header = new RouteHeaderBaseContract
        {
            Name = "X-Tenant",
            Mode = (HeaderMatchMode)99,
            Values = ["tenant-a"],
        };

        new RouteHeaderValidator().TestValidate(header)
            .ShouldHaveValidationErrorFor(h => h.Mode);
    }
}
