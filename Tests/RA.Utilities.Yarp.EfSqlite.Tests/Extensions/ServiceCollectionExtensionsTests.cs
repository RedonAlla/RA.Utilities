using System;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.EfSqlite.Extensions;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.EfSqlite.Tests.Extensions;

/// <summary>
/// Tests for <see cref="ServiceCollectionExtensions"/>.
/// </summary>
public sealed class ServiceCollectionExtensionsTests
{
    /// <summary>
    /// Verifies that the context is registered and configured with the SQLite provider.
    /// </summary>
    [Fact]
    public void AddYarpSqliteDbContext_ShouldRegisterContextWithSqliteProvider()
    {
        ServiceCollection services = new();
        services.AddYarpSqliteDbContext("Data Source=:memory:");

        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        YarpSqliteDbContext context = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

        context.Database.ProviderName.Should().Be("Microsoft.EntityFrameworkCore.Sqlite");
    }

    /// <summary>
    /// Verifies that <see cref="IYarpDataStore"/> resolves to the same scoped context instance.
    /// </summary>
    [Fact]
    public void AddYarpSqliteDbContext_ShouldResolveDataStoreToSameScopedInstance()
    {
        ServiceCollection services = new();
        services.AddYarpSqliteDbContext("Data Source=:memory:");

        using ServiceProvider provider = services.BuildServiceProvider();
        using IServiceScope scope = provider.CreateScope();

        YarpSqliteDbContext context = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

        scope.ServiceProvider.GetRequiredService<IYarpDataStore>().Should().BeSameAs(context);
    }

    /// <summary>
    /// Verifies that a missing connection string is rejected.
    /// </summary>
    /// <param name="connectionString">The invalid connection string.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddYarpSqliteDbContext_WithInvalidConnectionString_ShouldThrow(string? connectionString)
    {
        ServiceCollection services = new();

        Action act = () => services.AddYarpSqliteDbContext(connectionString!);

        act.Should().Throw<ArgumentException>();
    }
}
