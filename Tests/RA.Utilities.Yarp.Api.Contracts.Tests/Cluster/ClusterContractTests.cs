using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Cluster;

/// <summary>
/// Tests for <see cref="ClusterContract"/>.
/// </summary>
public sealed class ClusterContractTests
{
    /// <summary>
    /// Verifies that every property round-trips through its accessor.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        SessionAffinityBaseContract sessionAffinity = new() { AffinityKeyName = "affinity" };
        HealthCheckBaseContract healthCheck = new();
        HttpClientBaseContract httpClient = new() { MaxConnectionsPerServer = 10 };
        ForwarderRequestBaseContract httpRequest = new() { Version = new Version(2, 0) };
        DestinationBaseContract[] destinations = [new() { Name = "a", Address = "http://a" }];
        Dictionary<string, string> metadata = new() { ["env"] = "test" };

        var contract = new ClusterContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
            SessionAffinity = sessionAffinity,
            HealthCheck = healthCheck,
            HttpClient = httpClient,
            HttpRequest = httpRequest,
            Destinations = destinations,
            Metadata = metadata,
        };

        contract.ClusterId.Should().Be("cluster-1");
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
    public void LoadBalancingPolicy_ShouldDefaultToPowerOfTwoChoices()
    {
        new ClusterContract().LoadBalancingPolicy.Should().Be(LoadBalancingPolicies.PowerOfTwoChoices);
    }
}
