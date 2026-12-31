using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.LoadBalancing;
using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.SessionAffinity;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators;

/// <summary>
/// A minimal model used to drive the property validators through an <see cref="FluentValidation.InlineValidator{T}"/>.
/// </summary>
internal sealed class TestModel
{
    public string RouteId { get; set; } = "route-1";

    public string? Value { get; set; }

    public IReadOnlyList<string>? Methods { get; set; }
}

internal sealed class FakeLoadBalancingPolicy(string name) : ILoadBalancingPolicy
{
    public string Name { get; } = name;

    public DestinationState? PickDestination(
        HttpContext context,
        ClusterState cluster,
        IReadOnlyList<DestinationState> availableDestinations) => null;
}

internal sealed class FakeAvailableDestinationsPolicy(string name) : IAvailableDestinationsPolicy
{
    public string Name { get; } = name;

    public IReadOnlyList<DestinationState> GetAvailalableDestinations(
        ClusterConfig config,
        IReadOnlyList<DestinationState> allDestinations) => allDestinations;
}

internal sealed class FakeActiveHealthCheckPolicy(string name) : IActiveHealthCheckPolicy
{
    public string Name { get; } = name;

    public void ProbingCompleted(ClusterState cluster, IReadOnlyList<DestinationProbingResult> probingResults)
    {
    }
}

internal sealed class FakePassiveHealthCheckPolicy(string name) : IPassiveHealthCheckPolicy
{
    public string Name { get; } = name;

    public void RequestProxied(HttpContext context, ClusterState cluster, DestinationState destination)
    {
    }
}

internal sealed class FakeAffinityFailurePolicy(string name) : IAffinityFailurePolicy
{
    public string Name { get; } = name;

    public Task<bool> Handle(HttpContext context, ClusterState cluster, AffinityStatus affinityStatus) =>
        Task.FromResult(true);
}

internal sealed class FakeOutputCachePolicy : IOutputCachePolicy
{
    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellation) =>
        ValueTask.CompletedTask;

    public ValueTask ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellation) =>
        ValueTask.CompletedTask;

    public ValueTask ServeResponseAsync(OutputCacheContext context, CancellationToken cancellation) =>
        ValueTask.CompletedTask;
}

internal sealed class FakeAuthorizationPolicyProvider(params string[] registeredPolicies) : IAuthorizationPolicyProvider
{
    private static readonly AuthorizationPolicy Policy =
        new([new AssertionRequirement(_ => Task.FromResult(true))], []);

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) =>
        Task.FromResult(registeredPolicies.Contains(policyName, StringComparer.OrdinalIgnoreCase) ? Policy : null);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => Task.FromResult(Policy);

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => Task.FromResult<AuthorizationPolicy?>(null);
}

internal sealed class ThrowingAuthorizationPolicyProvider : IAuthorizationPolicyProvider
{
    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName) =>
        throw new InvalidOperationException("policy provider failure");

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() =>
        Task.FromResult(new AuthorizationPolicy([new AssertionRequirement(_ => Task.FromResult(true))], []));

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => Task.FromResult<AuthorizationPolicy?>(null);
}

internal sealed class FakeCorsPolicyProvider(params string[] registeredPolicies) : ICorsPolicyProvider
{
    private static readonly CorsPolicy Policy = new();

    public Task<CorsPolicy?> GetPolicyAsync(HttpContext context, string? policyName) =>
        Task.FromResult(registeredPolicies.Contains(policyName, StringComparer.OrdinalIgnoreCase) ? Policy : null);
}

internal sealed class ThrowingCorsPolicyProvider : ICorsPolicyProvider
{
    public Task<CorsPolicy?> GetPolicyAsync(HttpContext context, string? policyName) =>
        throw new InvalidOperationException("cors provider failure");
}

internal sealed class TestOptionsMonitor<T>(T value) : IOptionsMonitor<T>
{
    public T CurrentValue { get; } = value;

    public T Get(string? name) => CurrentValue;

    public IDisposable? OnChange(Action<T, string?> listener) => new NoopDisposable();

    private sealed class NoopDisposable : IDisposable
    {
        public void Dispose()
        {
        }
    }
}

/// <summary>
/// An in-memory SQLite implementation of <see cref="IYarpDataStore"/> for validator tests.
/// </summary>
internal sealed class TestYarpDataStore(DbContextOptions<TestYarpDataStore> options)
    : DbContext(options), IYarpDataStore
{
    public DbSet<ClusterEntity> Clusters => Set<ClusterEntity>();

    public DbSet<ClusterMetadataEntity> ClusterMetadata => Set<ClusterMetadataEntity>();

    public DbSet<DestinationEntity> Destinations => Set<DestinationEntity>();

    public DbSet<DestinationMetadataEntity> DestinationMetadata => Set<DestinationMetadataEntity>();

    public DbSet<RouteEntity> Routes => Set<RouteEntity>();

    public DbSet<RouteMetadataEntity> RouteMetadata => Set<RouteMetadataEntity>();

    public DbSet<RouteTransformEntity> RouteTransforms => Set<RouteTransformEntity>();

    public DbSet<HealthCheckEntity> HealthChecks => Set<HealthCheckEntity>();

    public DbSet<HttpClientEntity> HttpClients => Set<HttpClientEntity>();

    public DbSet<SessionAffinityEntity> SessionAffinity => Set<SessionAffinityEntity>();

    public DbSet<ActiveHealthCheckEntity> ActiveHealthChecks => Set<ActiveHealthCheckEntity>();

    public DbSet<ForwarderRequestEntity> ForwarderRequests => Set<ForwarderRequestEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IYarpDataStore).Assembly);
}

/// <summary>
/// Keeps an in-memory SQLite connection open for the lifetime of the fixture.
/// </summary>
internal sealed class TestDataStoreFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    private TestDataStoreFixture(SqliteConnection connection)
    {
        _connection = connection;

        DbContextOptions<TestYarpDataStore> options = new DbContextOptionsBuilder<TestYarpDataStore>()
            .UseSqlite(connection)
            .Options;

        Context = new TestYarpDataStore(options);
        Context.Database.EnsureCreated();
    }

    public TestYarpDataStore Context { get; }

    public static TestDataStoreFixture Create()
    {
        SqliteConnection connection = new("Data Source=:memory:");
        connection.Open();

        return new TestDataStoreFixture(connection);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
