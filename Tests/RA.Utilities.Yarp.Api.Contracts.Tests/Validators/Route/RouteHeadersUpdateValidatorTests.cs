using FluentAssertions;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteHeadersUpdateValidator"/>.
/// </summary>
public sealed class RouteHeadersUpdateValidatorTests
{
    [Fact]
    public void UniqueNames_ShouldPass()
    {
        RouteHeaderBaseContract[] headers =
        [
            new() { Name = "X-Tenant", Values = ["tenant-a"] },
            new() { Name = "X-Region", Values = ["eu"] },
        ];

        new RouteHeadersUpdateValidator().TestValidate(headers).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicateNames_ShouldFail_CaseInsensitive()
    {
        RouteHeaderBaseContract[] headers =
        [
            new() { Name = "X-Tenant", Values = ["tenant-a"] },
            new() { Name = "x-tenant", Values = ["tenant-b"] },
        ];

        TestValidationResult<RouteHeaderBaseContract[]> result =
            new RouteHeadersUpdateValidator().TestValidate(headers);

        result.Errors.Should().Contain(error =>
            error.ErrorMessage.Contains("Header names must be unique"));
    }

    [Fact]
    public void InvalidHeader_ShouldFail()
    {
        RouteHeaderBaseContract[] headers =
        [
            new() { Name = "", Values = ["tenant-a"] },
        ];

        TestValidationResult<RouteHeaderBaseContract[]> result =
            new RouteHeadersUpdateValidator().TestValidate(headers);

        result.ShouldHaveValidationErrorFor("headers[0].Name");
    }
}
