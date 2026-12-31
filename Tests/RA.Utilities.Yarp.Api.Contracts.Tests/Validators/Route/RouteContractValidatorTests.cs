using System;
using System.Collections.Generic;
using FluentAssertions;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteContractValidator"/>.
/// </summary>
public sealed class RouteContractValidatorTests
{
    [Fact]
    public async Task ValidRoute_ShouldPass()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api/orders" },
        });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task RouteId_ShouldBeRequiredAndBounded()
    {
        RouteContractValidator validator = CreateValidator();

        (await validator.TestValidateAsync(new RouteContract { Match = new() { Path = "/api" } }))
            .ShouldHaveValidationErrorFor(x => x.RouteId);
        (await validator.TestValidateAsync(new RouteContract { RouteId = "ab", Match = new() { Path = "/api" } }))
            .ShouldHaveValidationErrorFor(x => x.RouteId);
    }

    [Fact]
    public async Task Match_ShouldBeRequired()
    {
        TestValidationResult<RouteContract> result =
            await CreateValidator().TestValidateAsync(new RouteContract { RouteId = "route-1" });

        result.ShouldHaveValidationErrorFor(x => x.Match);
    }

    [Fact]
    public async Task RegisteredPolicies_ShouldPass()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            AuthorizationPolicy = "custom-auth",
            CorsPolicy = "custom-cors",
            RateLimiterPolicy = "custom-rate-limit",
            OutputCachePolicy = "custom-output-cache",
            TimeoutPolicy = "custom-timeout",
        });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task UnregisteredRateLimiterPolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            RateLimiterPolicy = "missing",
        });

        result.ShouldHaveValidationErrorFor(x => x.RateLimiterPolicy)
            .WithErrorMessage("RateLimiter policy 'missing' not found for route 'route-1'.");
    }

    [Fact]
    public async Task UnregisteredOutputCachePolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            OutputCachePolicy = "missing",
        });

        result.ShouldHaveValidationErrorFor(x => x.OutputCachePolicy)
            .WithErrorMessage("OutputCache policy 'missing' not found for route 'route-1'.");
    }

    [Fact]
    public async Task Metadata_ShouldBeValidated()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Metadata = new Dictionary<string, string>
            {
                [" "] = "value",
                ["owner"] = null!,
            },
        });

        result.ShouldHaveValidationErrorFor(x => x.Metadata)
            .WithErrorMessage("Metadata keys must not be empty or whitespace.");
        result.Errors.Should().Contain(error =>
            error.ErrorMessage.Contains("Metadata value for key 'owner' must not be null."));
    }

    [Fact]
    public async Task UnregisteredAuthorizationPolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            AuthorizationPolicy = "missing",
        });

        result.ShouldHaveValidationErrorFor(x => x.AuthorizationPolicy);
    }

    [Fact]
    public async Task UnregisteredCorsPolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            CorsPolicy = "missing",
        });

        result.ShouldHaveValidationErrorFor(x => x.CorsPolicy);
    }

    [Fact]
    public async Task UnregisteredTimeoutPolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            TimeoutPolicy = "missing",
        });

        result.ShouldHaveValidationErrorFor(x => x.TimeoutPolicy);
    }

    [Fact]
    public async Task NonPositiveTimeout_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Timeout = TimeSpan.Zero,
        });

        result.ShouldHaveValidationErrorFor(x => x.Timeout);
    }

    [Fact]
    public async Task TimeoutAndTimeoutPolicy_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            TimeoutPolicy = "custom-timeout",
            Timeout = TimeSpan.FromSeconds(10),
        });

        result.ShouldHaveValidationErrorFor(x => x.Timeout)
            .WithErrorMessage("Route 'route-1' cannot specify both Timeout and TimeoutPolicy.");
    }

    [Fact]
    public async Task EmptyTransform_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Transforms = [new Dictionary<string, string>()],
        });

        result.ShouldHaveValidationErrorFor("Transforms[0]");
    }

    [Fact]
    public async Task TransformWithoutValue_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Transforms =
            [
                new Dictionary<string, string> { ["PathRemovePrefix"] = null! },
            ],
        });

        result.ShouldHaveValidationErrorFor("Transforms[0]");
    }

    [Fact]
    public async Task TransformWithoutName_ShouldFail()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Transforms =
            [
                new Dictionary<string, string> { [""] = "/api" },
            ],
        });

        result.ShouldHaveValidationErrorFor("Transforms[0]");
    }

    [Fact]
    public async Task ValidTransforms_ShouldPass()
    {
        TestValidationResult<RouteContract> result = await CreateValidator().TestValidateAsync(new RouteContract
        {
            RouteId = "route-1",
            Match = new() { Path = "/api" },
            Transforms =
            [
                new Dictionary<string, string> { ["PathRemovePrefix"] = "/api" },
            ],
        });

        result.ShouldNotHaveValidationErrorFor("Transforms[0]");
    }

    private static RouteContractValidator CreateValidator()
    {
        var timeoutOptions = new RequestTimeoutOptions();
        timeoutOptions.Policies["custom-timeout"] = new RequestTimeoutPolicy();

        var rateLimiterOptions = new RateLimiterOptions();
        rateLimiterOptions.AddFixedWindowLimiter("custom-rate-limit", limiter =>
        {
            limiter.PermitLimit = 1;
            limiter.Window = TimeSpan.FromSeconds(1);
        });

        var outputCacheOptions = new OutputCacheOptions();
        outputCacheOptions.AddPolicy("custom-output-cache", new FakeOutputCachePolicy());

        return new RouteContractValidator(
            new FakeAuthorizationPolicyProvider("custom-auth"),
            new FakeCorsPolicyProvider("custom-cors"),
            new TestOptionsMonitor<RequestTimeoutOptions>(timeoutOptions),
            new TestOptionsMonitor<RateLimiterOptions>(rateLimiterOptions),
            new TestOptionsMonitor<OutputCacheOptions>(outputCacheOptions));
    }
}
