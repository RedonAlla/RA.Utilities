using System;
using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Route;

/// <summary>
/// Tests for <see cref="RouteContract"/>.
/// </summary>
public sealed class RouteContractTests
{
    /// <summary>
    /// Verifies that every property round-trips through its accessor.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        RouteMatchBaseContract match = new() { Path = "/api" };
        Dictionary<string, string> metadata = new() { ["env"] = "test" };
        Dictionary<string, string>[] transforms =
        [
            new() { ["PathRemovePrefix"] = "/api" },
        ];

        var contract = new RouteContract
        {
            RouteId = "route-1",
            Match = match,
            Order = 3,
            ClusterId = "cluster-1",
            AuthorizationPolicy = "auth",
            RateLimiterPolicy = "rate",
            OutputCachePolicy = "cache",
            TimeoutPolicy = "timeout",
            Timeout = TimeSpan.FromSeconds(10),
            CorsPolicy = "cors",
            MaxRequestBodySize = 4096,
            Metadata = metadata,
            Transforms = transforms,
        };

        contract.RouteId.Should().Be("route-1");
        contract.Match.Should().BeSameAs(match);
        contract.Order.Should().Be(3);
        contract.ClusterId.Should().Be("cluster-1");
        contract.AuthorizationPolicy.Should().Be("auth");
        contract.RateLimiterPolicy.Should().Be("rate");
        contract.OutputCachePolicy.Should().Be("cache");
        contract.TimeoutPolicy.Should().Be("timeout");
        contract.Timeout.Should().Be(TimeSpan.FromSeconds(10));
        contract.CorsPolicy.Should().Be("cors");
        contract.MaxRequestBodySize.Should().Be(4096);
        contract.Metadata.Should().BeSameAs(metadata);
        contract.Transforms.Should().BeSameAs(transforms);
    }
}
