using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteTransformUpdateContractValidator"/>.
/// </summary>
public sealed class RouteTransformUpdateContractValidatorTests
{
    [Fact]
    public void ValidValue_ShouldPass()
    {
        var transform = new RouteTransformUpdateContract { Value = "/api" };

        new RouteTransformUpdateContractValidator()
            .TestValidate(transform)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void NullValue_ShouldFail()
    {
        var transform = new RouteTransformUpdateContract { Value = null! };

        new RouteTransformUpdateContractValidator()
            .TestValidate(transform)
            .ShouldHaveValidationErrorFor(t => t.Value);
    }
}
