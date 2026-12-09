using FluentAssertions;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteTransformsUpdateValidator"/>.
/// </summary>
public sealed class RouteTransformsUpdateValidatorTests
{
    [Fact]
    public void UniqueEntries_ShouldPass()
    {
        RouteTransformContract[] transforms =
        [
            new() { Position = 0, Key = "PathRemovePrefix", Value = "/api" },
            new() { Position = 0, Key = "PathPrefix", Value = "/v1" },
            new() { Position = 1, Key = "PathRemovePrefix", Value = "/api" },
        ];

        new RouteTransformsUpdateValidator().TestValidate(transforms).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicatePositionAndKey_ShouldFail()
    {
        RouteTransformContract[] transforms =
        [
            new() { Position = 0, Key = "PathRemovePrefix", Value = "/api" },
            new() { Position = 0, Key = "PathRemovePrefix", Value = "/v2" },
        ];

        TestValidationResult<RouteTransformContract[]> result =
            new RouteTransformsUpdateValidator().TestValidate(transforms);

        result.Errors.Should().Contain(error =>
            error.ErrorMessage.Contains("Position and Key combinations must be unique"));
    }

    [Fact]
    public void InvalidTransform_ShouldFail()
    {
        RouteTransformContract[] transforms =
        [
            new() { Position = -1, Key = "PathRemovePrefix", Value = "/api" },
        ];

        new RouteTransformsUpdateValidator().TestValidate(transforms)
            .ShouldHaveValidationErrorFor("transforms[0].Position");
    }
}
