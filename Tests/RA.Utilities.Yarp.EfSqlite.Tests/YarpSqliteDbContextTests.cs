using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.EfSqlite.Tests;

/// <summary>
/// Tests for <see cref="YarpSqliteDbContext"/>.
/// </summary>
public sealed class YarpSqliteDbContextTests
{
    /// <summary>
    /// Verifies that the context applies every configuration from the entities assembly.
    /// </summary>
    [Fact]
    public void Model_ShouldApplyAllYarpEntityConfigurations()
    {
        using var fixture = SqliteContextFixture.Create();

        var tables = fixture.Context.Model.GetEntityTypes()
            .Select(entityType => entityType.GetTableName())
            .OfType<string>()
            .ToList();

        tables.Should().BeEquivalentTo(
            "ActiveHealthChecks",
            "ClusterMetadata",
            "Clusters",
            "DestinationMetadata",
            "Destinations",
            "ForwarderRequests",
            "HealthChecks",
            "HttpClients",
            "PassiveHealthChecks",
            "RouteHeaders",
            "RouteHosts",
            "RouteMatches",
            "RouteMetadata",
            "RouteQueryParameters",
            "Routes",
            "RouteTransforms",
            "SessionAffinities",
            "SessionAffinityCookies",
            "WebProxies");
    }

    /// <summary>
    /// Verifies that the unique index on <see cref="RouteEntity.RouteId"/> comes through from the entities package.
    /// </summary>
    [Fact]
    public void Model_ShouldDefineUniqueRouteIdIndex()
    {
        using var fixture = SqliteContextFixture.Create();

        IEntityType? routeType = fixture.Context.Model.FindEntityType(typeof(RouteEntity));

        routeType.Should().NotBeNull();
        routeType.GetIndexes().Should().Contain(
            index => index.IsUnique && index.Properties.Any(property => property.Name == nameof(RouteEntity.RouteId)));
    }

    /// <summary>
    /// Verifies that changes saved through <see cref="IYarpDataStore"/> are persisted and readable.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Fact]
    public async Task SaveChangesAsync_ThroughDataStore_ShouldPersistCluster()
    {
        using var fixture = SqliteContextFixture.Create();
        await fixture.Context.Database.EnsureCreatedAsync();

        ((IYarpDataStore)fixture.Context).Clusters.Add(new ClusterEntity { ClusterId = "cluster-1" });

        int written = await ((IYarpDataStore)fixture.Context).SaveChangesAsync(CancellationToken.None);

        written.Should().Be(1);
        (await ((IYarpDataStore)fixture.Context).Clusters.CountAsync()).Should().Be(1);
    }

    /// <summary>
    /// Verifies that every <see cref="IYarpDataStore"/> member resolves to the entity set it declares.
    /// </summary>
    [Fact]
    public void DataStoreMembers_ShouldResolveToExpectedEntitySets()
    {
        using var fixture = SqliteContextFixture.Create();
        IYarpDataStore store = fixture.Context;

        Dictionary<string, Type> expected = new()
        {
            [nameof(IYarpDataStore.Clusters)] = typeof(ClusterEntity),
            [nameof(IYarpDataStore.ClusterMetadata)] = typeof(ClusterMetadataEntity),
            [nameof(IYarpDataStore.Destinations)] = typeof(DestinationEntity),
            [nameof(IYarpDataStore.DestinationMetadata)] = typeof(DestinationMetadataEntity),
            [nameof(IYarpDataStore.Routes)] = typeof(RouteEntity),
            [nameof(IYarpDataStore.RouteMetadata)] = typeof(RouteMetadataEntity),
            [nameof(IYarpDataStore.RouteTransforms)] = typeof(RouteTransformEntity),
            [nameof(IYarpDataStore.HealthChecks)] = typeof(HealthCheckEntity),
            [nameof(IYarpDataStore.HttpClients)] = typeof(HttpClientEntity),
            [nameof(IYarpDataStore.SessionAffinity)] = typeof(SessionAffinityEntity),
            [nameof(IYarpDataStore.ActiveHealthChecks)] = typeof(ActiveHealthCheckEntity),
            [nameof(IYarpDataStore.ForwarderRequests)] = typeof(ForwarderRequestEntity),
        };

        foreach (KeyValuePair<string, Type> member in expected)
        {
            PropertyInfo property = typeof(IYarpDataStore).GetProperty(member.Key)!;
            var set = (IQueryable)property.GetValue(store)!;

            set.ElementType.Should().Be(member.Value);
        }
    }

    /// <summary>
    /// Creates an in-memory SQLite context that lives as long as the fixture.
    /// </summary>
    private sealed class SqliteContextFixture : IDisposable
    {
        private readonly SqliteConnection connection;

        private SqliteContextFixture(SqliteConnection connection)
        {
            this.connection = connection;

            DbContextOptions<YarpSqliteDbContext> options = new DbContextOptionsBuilder<YarpSqliteDbContext>()
                .UseSqlite(connection)
                .Options;

            Context = new YarpSqliteDbContext(options);
        }

        /// <summary>
        /// Gets the context under test.
        /// </summary>
        public YarpSqliteDbContext Context { get; }

        /// <summary>
        /// Creates a fixture backed by an open in-memory SQLite connection.
        /// </summary>
        /// <returns>The fixture.</returns>
        public static SqliteContextFixture Create()
        {
            SqliteConnection connection = new("Data Source=:memory:");
            connection.Open();

            return new SqliteContextFixture(connection);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Context.Dispose();
            connection.Dispose();
        }
    }
}
