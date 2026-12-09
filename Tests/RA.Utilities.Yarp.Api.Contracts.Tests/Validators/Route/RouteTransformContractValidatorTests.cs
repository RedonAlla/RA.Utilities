using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteTransformContractValidator"/>.
/// </summary>
public sealed class RouteTransformContractValidatorTests
{
    [Fact]
    public void ValidTransform_ShouldPass()
    {
        var transform = new RouteTransformContract
        {
            Position = 0,
            Key = "PathRemovePrefix",
            Value = "/api",
        };

        new RouteTransformContractValidator()
            .TestValidate(transform)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void NegativePosition_ShouldFail()
    {
        var transform = new RouteTransformContract
        {
            Position = -1,
            Key = "PathRemovePrefix",
            Value = "/api",
        };

        new RouteTransformContractValidator()
            .TestValidate(transform)
            .ShouldHaveValidationErrorFor(t => t.Position);
    }

    [Fact]
    public void EmptyKey_ShouldFail()
    {
        var transform = new RouteTransformContract
        {
            Position = 0,
            Key = "",
            Value = "/api",
        };

        new RouteTransformContractValidator()
            .TestValidate(transform)
            .ShouldHaveValidationErrorFor(t => t.Key);
    }

    [Fact]
    public void NullValue_ShouldFail()
    {
        var transform = new RouteTransformContract
        {
            Position = 0,
            Key = "PathRemovePrefix",
            Value = null!,
        };

        new RouteTransformContractValidator()
            .TestValidate(transform)
            .ShouldHaveValidationErrorFor(t => t.Value);
    }
}
