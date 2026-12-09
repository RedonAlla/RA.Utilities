using System;
using System.Linq;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.EfSqlite.Extensions;

namespace RA.Utilities.Yarp.EfSqlite.Tests.Extensions;

/// <summary>
/// Tests for <see cref="ServiceProviderExtensions"/>.
/// </summary>
public sealed class ServiceProviderExtensionsTests
{
    /// <summary>
    /// Verifies that the schema is created and that repeated calls leave it intact.
    /// </summary>
    [Fact]
    public void EnsureProxyConfigDatabaseCreated_ShouldCreateSchema()
    {
        using var fixture = ScopedProviderFixture.Create();

        fixture.Provider.EnsureProxyConfigDatabaseCreated();
        fixture.Provider.EnsureProxyConfigDatabaseCreated();

        using IServiceScope scope = fixture.Provider.CreateScope();
        YarpSqliteDbContext context = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

        context.Database.CanConnect().Should().BeTrue();
        context.Clusters.Should().BeEmpty();
        context.Routes.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that sample configuration is seeded into an empty database.
    /// </summary>
    [Fact]
    public void SeedProxyConfigDatabase_ShouldInsertSampleConfiguration_WhenEmpty()
    {
        using var fixture = ScopedProviderFixture.Create();
        fixture.Provider.EnsureProxyConfigDatabaseCreated();

        fixture.Provider.SeedProxyConfigDatabase();

        using IServiceScope scope = fixture.Provider.CreateScope();
        YarpSqliteDbContext context = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

        context.Clusters.Count().Should().Be(2);
        context.Routes.Count().Should().Be(2);
    }

    /// <summary>
    /// Verifies that seeding does not duplicate data when the database is already populated.
    /// </summary>
    [Fact]
    public void SeedProxyConfigDatabase_ShouldNotDuplicateData_WhenCalledTwice()
    {
        using var fixture = ScopedProviderFixture.Create();
        fixture.Provider.EnsureProxyConfigDatabaseCreated();
        fixture.Provider.SeedProxyConfigDatabase();

        fixture.Provider.SeedProxyConfigDatabase();

        using IServiceScope scope = fixture.Provider.CreateScope();
        YarpSqliteDbContext context = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

        context.Clusters.Count().Should().Be(2);
        context.Routes.Count().Should().Be(2);
    }

    /// <summary>
    /// Keeps a shared in-memory SQLite database alive while the helpers open their own scopes.
    /// </summary>
    private sealed class ScopedProviderFixture : IDisposable
    {
        private readonly SqliteConnection keepAlive;

        private ScopedProviderFixture(SqliteConnection keepAlive, ServiceProvider provider)
        {
            this.keepAlive = keepAlive;
            Provider = provider;
        }

        /// <summary>
        /// Gets the root provider the helpers are called on.
        /// </summary>
        public ServiceProvider Provider { get; }

        /// <summary>
        /// Creates a provider backed by a shared in-memory SQLite database.
        /// </summary>
        /// <returns>The fixture.</returns>
        public static ScopedProviderFixture Create()
        {
            string connectionString = $"Data Source=file:{Guid.NewGuid():N}?mode=memory&cache=shared";
            SqliteConnection keepAlive = new(connectionString);
            keepAlive.Open();

            ServiceCollection services = new();
            services.AddYarpSqliteDbContext(connectionString);

            return new ScopedProviderFixture(keepAlive, services.BuildServiceProvider());
        }

        /// <inheritdoc />
        public void Dispose()
        {
            Provider.Dispose();
            keepAlive.Dispose();
        }
    }
}
