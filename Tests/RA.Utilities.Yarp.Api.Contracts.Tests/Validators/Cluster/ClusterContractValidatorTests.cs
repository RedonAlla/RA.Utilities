using System;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.LoadBalancing;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="ClusterContractValidator"/>.
/// </summary>
public sealed class ClusterContractValidatorTests
{
    [Fact]
    public async Task ValidCluster_ShouldPass()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = LoadBalancingPolicies.PowerOfTwoChoices,
            SessionAffinity = new() { AffinityKeyName = "affinity" },
            HealthCheck = new(),
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task ClusterId_ShouldBeRequiredAndBounded()
    {
        using var fixture = TestDataStoreFixture.Create();
        ClusterContractValidator validator = CreateValidator(fixture.Context);

        (await validator.TestValidateAsync(new ClusterContract { ClusterId = "" }))
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
        (await validator.TestValidateAsync(new ClusterContract { ClusterId = "ab" }))
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
        (await validator.TestValidateAsync(new ClusterContract { ClusterId = new string('a', 201) }))
            .ShouldHaveValidationErrorFor(x => x.ClusterId);
    }

    [Fact]
    public async Task LoadBalancingPolicy_ShouldRejectUnregisteredPolicy()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = "Random",
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldHaveValidationErrorFor(x => x.LoadBalancingPolicy);
    }

    [Fact]
    public async Task LoadBalancingPolicy_ShouldAllowNull()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            LoadBalancingPolicy = null,
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldNotHaveValidationErrorFor(x => x.LoadBalancingPolicy);
    }

    [Fact]
    public async Task Destinations_ShouldBeValidated()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            Destinations =
            [
                new() { Name = "orders-a", Address = "not-a-uri" },
            ],
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldHaveValidationErrorFor("Destinations[0].Address");
    }

    [Fact]
    public async Task HttpClient_ShouldBeValidated()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            HttpClient = new() { MaxConnectionsPerServer = 0 },
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldHaveValidationErrorFor("HttpClient.MaxConnectionsPerServer");
    }

    [Fact]
    public async Task HttpRequest_ShouldBeValidated()
    {
        using var fixture = TestDataStoreFixture.Create();

        var cluster = new ClusterContract
        {
            ClusterId = "cluster-1",
            HttpRequest = new() { Version = new("9.9") },
        };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldHaveValidationErrorFor("HttpRequest.Version");
    }

    [Fact]
    public async Task ClusterId_ShouldFailUniqueness_WhenStoreContainsAnotherCluster()
    {
        using var fixture = TestDataStoreFixture.Create();
        fixture.Context.Clusters.Add(new ClusterEntity
        {
            Id = Guid.NewGuid(),
            ClusterId = "other-cluster",
        });
        await fixture.Context.SaveChangesAsync();

        var cluster = new ClusterContract { ClusterId = "cluster-1" };

        TestValidationResult<ClusterContract> result = await CreateValidator(fixture.Context).TestValidateAsync(cluster);

        result.ShouldHaveValidationErrorFor(x => x.ClusterId);
    }

    private static ClusterContractValidator CreateValidator(IYarpDataStore dataStore) => new(
        [new FakeAvailableDestinationsPolicy(HealthCheckConstants.AvailableDestinations.HealthyOrPanic)],
        [new FakeLoadBalancingPolicy(LoadBalancingPolicies.PowerOfTwoChoices)],
        [new FakeAffinityFailurePolicy("Redistribute")],
        [new FakeActiveHealthCheckPolicy(HealthCheckConstants.ActivePolicy.ConsecutiveFailures)],
        [new FakePassiveHealthCheckPolicy(HealthCheckConstants.PassivePolicy.TransportFailureRate)],
        dataStore);
}
