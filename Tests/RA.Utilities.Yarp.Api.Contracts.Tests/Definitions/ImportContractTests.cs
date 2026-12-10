using System;
using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Definitions;

/// <summary>
/// Tests for the YARP JSON configuration import contracts.
/// </summary>
public sealed class ImportContractTests
{
    /// <summary>
    /// Verifies that every property of <see cref="ClusterImportContract"/> round-trips.
    /// </summary>
    [Fact]
    public void ClusterImportContract_ShouldRoundTrip()
    {
        SessionAffinityBaseContract sessionAffinity = new() { AffinityKeyName = "affinity" };
        HealthCheckBaseContract healthCheck = new();
        HttpClientBaseContract httpClient = new();
        ForwarderRequestBaseContract httpRequest = new();
        Dictionary<string, DestinationImportContract> destinations = new()
        {
            ["a"] = new() { Address = "http://a" },
        };
        Dictionary<string, string> metadata = new() { ["env"] = "test" };

        var contract = new ClusterImportContract
        {
            LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
            SessionAffinity = sessionAffinity,
            HealthCheck = healthCheck,
            HttpClient = httpClient,
            HttpRequest = httpRequest,
            Destinations = destinations,
            Metadata = metadata,
        };

        contract.LoadBalancingPolicy.Should().Be(LoadBalancingPolicies.RoundRobin);
        contract.SessionAffinity.Should().BeSameAs(sessionAffinity);
        contract.HealthCheck.Should().BeSameAs(healthCheck);
        contract.HttpClient.Should().BeSameAs(httpClient);
        contract.HttpRequest.Should().BeSameAs(httpRequest);
        contract.Destinations.Should().BeSameAs(destinations);
        contract.Metadata.Should().BeSameAs(metadata);
    }

    /// <summary>
    /// Verifies that the load balancing policy defaults to power of two choices.
    /// </summary>
    [Fact]
    public void ClusterImportContract_LoadBalancingPolicy_ShouldDefaultToPowerOfTwoChoices()
    {
        new ClusterImportContract().LoadBalancingPolicy.Should().Be(LoadBalancingPolicies.PowerOfTwoChoices);
    }

    /// <summary>
    /// Verifies that every property of <see cref="DestinationImportContract"/> round-trips.
    /// </summary>
    [Fact]
    public void DestinationImportContract_ShouldRoundTrip()
    {
        Dictionary<string, string> metadata = new() { ["env"] = "test" };

        var contract = new DestinationImportContract
        {
            Address = "http://a",
            Health = "http://a/health",
            Metadata = metadata,
            Host = "a.internal",
        };

        contract.Address.Should().Be("http://a");
        contract.Health.Should().Be("http://a/health");
        contract.Metadata.Should().BeSameAs(metadata);
        contract.Host.Should().Be("a.internal");
    }

    /// <summary>
    /// Verifies that the imported ids round-trip and default to empty arrays.
    /// </summary>
    [Fact]
    public void ImportResultContract_ShouldRoundTripAndDefaultToEmptyArrays()
    {
        var empty = new ImportResultContract();
        empty.Clusters.Should().BeEmpty();
        empty.Routes.Should().BeEmpty();

        string[] clusters = ["cluster-1"];
        string[] routes = ["route-1"];
        var contract = new ImportResultContract { Clusters = clusters, Routes = routes };

        contract.Clusters.Should().BeSameAs(clusters);
        contract.Routes.Should().BeSameAs(routes);
    }

    /// <summary>
    /// Verifies that every property of <see cref="ProxyConfigFileContract"/> and
    /// <see cref="ReverseProxySectionContract"/> round-trips.
    /// </summary>
    [Fact]
    public void ProxyConfigFileContract_ShouldRoundTrip()
    {
        Dictionary<string, RouteImportContract> routes = new()
        {
            ["route-1"] = new() { Match = new(), ClusterId = "cluster-1" },
        };
        Dictionary<string, ClusterImportContract> clusters = new()
        {
            ["cluster-1"] = new(),
        };
        var section = new ReverseProxySectionContract { Routes = routes, Clusters = clusters };
        var file = new ProxyConfigFileContract { ReverseProxy = section };

        file.ReverseProxy.Should().BeSameAs(section);
        section.Routes.Should().BeSameAs(routes);
        section.Clusters.Should().BeSameAs(clusters);
    }

    /// <summary>
    /// Verifies that every property of <see cref="RouteImportContract"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteImportContract_ShouldRoundTrip()
    {
        RouteMatchBaseContract match = new() { Path = "/api" };
        Dictionary<string, string> metadata = new() { ["env"] = "test" };
        Dictionary<string, string>[] transforms =
        [
            new() { ["PathRemovePrefix"] = "/api" },
        ];

        var contract = new RouteImportContract
        {
            Match = match,
            Order = 2,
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

        contract.Match.Should().BeSameAs(match);
        contract.Order.Should().Be(2);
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
