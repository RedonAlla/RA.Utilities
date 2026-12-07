using System.Linq;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence.Tests;

/// <summary>
/// Tests for <see cref="DataStoreProxyConfigExtensions"/>.
/// </summary>
public sealed class DataStoreProxyConfigExtensionsTests
{
    /// <summary>
    /// Verifies that the data store provider and configuration are registered as singletons.
    /// </summary>
    [Fact]
    public void LoadFromDataBase_ShouldRegisterProviderAndConfigAsSingletons()
    {
        var services = new ServiceCollection();
        var builder = new FakeReverseProxyBuilder(services);

        IReverseProxyBuilder result = builder.LoadFromDataBase();

        result.Should().BeSameAs(builder);

        ServiceDescriptor providerDescriptor =
            services.Single(descriptor => descriptor.ServiceType == typeof(IProxyConfigProvider));
        providerDescriptor.Lifetime.Should().Be(ServiceLifetime.Singleton);
        providerDescriptor.ImplementationType.Should().Be<DataStoreProxyConfigProvider>();

        ServiceDescriptor configDescriptor =
            services.Single(descriptor => descriptor.ServiceType == typeof(IProxyConfig));
        configDescriptor.Lifetime.Should().Be(ServiceLifetime.Singleton);
        configDescriptor.ImplementationType.Should().Be<DataStoreProxyConfig>();
    }

    private sealed class FakeReverseProxyBuilder(IServiceCollection services) : IReverseProxyBuilder
    {
        public IServiceCollection Services { get; } = services;
    }
}
