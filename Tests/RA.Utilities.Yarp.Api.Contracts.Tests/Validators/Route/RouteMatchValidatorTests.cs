using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteMatchValidator"/>.
/// </summary>
public sealed class RouteMatchValidatorTests
{
    [Fact]
    public void EmptyMatch_ShouldFail()
    {
        new RouteMatchValidator("route-1")
            .TestValidate(new RouteMatchBaseContract())
            .ShouldHaveValidationErrorFor(m => m.Path);
    }

    [Fact]
    public void ValidPath_ShouldPass()
    {
        var match = new RouteMatchBaseContract { Path = "/api/orders/{id}" };

        new RouteMatchValidator("route-1").TestValidate(match).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PathWithoutLeadingSlash_ShouldFail()
    {
        var match = new RouteMatchBaseContract { Path = "api/orders" };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor(m => m.Path);
    }

    [Fact]
    public void UnsupportedMethod_ShouldFail()
    {
        var match = new RouteMatchBaseContract { Methods = ["FETCH"] };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor(m => m.Methods);
    }

    [Fact]
    public void InvalidHost_ShouldFail()
    {
        var match = new RouteMatchBaseContract { Hosts = ["https://example.com"] };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor("Hosts[0]");
    }

    [Fact]
    public void InvalidHeader_ShouldFail()
    {
        var match = new RouteMatchBaseContract
        {
            Headers = [new() { Name = "ab", Values = ["tenant-a"] }],
        };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor("Headers[0].Name");
    }

    [Fact]
    public void InvalidQueryParameter_ShouldFail()
    {
        var match = new RouteMatchBaseContract
        {
            QueryParameters = [new() { Name = "", Values = ["1"] }],
        };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor("QueryParameters[0].Name");
    }

    [Fact]
    public void DuplicateHeaderNames_ShouldFail_CaseInsensitive()
    {
        var match = new RouteMatchBaseContract
        {
            Headers =
            [
                new() { Name = "X-Tenant", Values = ["tenant-a"] },
                new() { Name = "x-tenant", Values = ["tenant-b"] },
            ],
        };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor(m => m.Headers)
            .WithErrorMessage("Header names must be unique (case-insensitive) for route 'route-1'.");
    }

    [Fact]
    public void DuplicateQueryParameterNames_ShouldFail_CaseInsensitive()
    {
        var match = new RouteMatchBaseContract
        {
            QueryParameters =
            [
                new() { Name = "version", Values = ["1"] },
                new() { Name = "VERSION", Values = ["2"] },
            ],
        };

        new RouteMatchValidator("route-1").TestValidate(match)
            .ShouldHaveValidationErrorFor(m => m.QueryParameters)
            .WithErrorMessage("Query parameter names must be unique (case-insensitive) for route 'route-1'.");
    }
}
