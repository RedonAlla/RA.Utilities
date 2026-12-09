using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Integrations.Abstractions;
using RA.Utilities.Integrations.Extensions;

namespace RA.Utilities.Integrations.Tests.Extensions;

/// <summary>
/// Contains unit tests for the <see cref="RA.Utilities.Integrations.Extensions.ServiceCollectionExtensions"/> class.
/// </summary>
public class ServiceCollectionExtensionsTests
{
    /// <summary>
    /// Verifies that the typed client is registered and configured from the bound settings section.
    /// </summary>
    [Fact]
    public void AddHttpClientIntegration_ShouldConfigureTypedClientFromSettings()
    {
        // Arrange
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Weather:BaseUrl"] = "https://weather.example.com/api/",
                ["Weather:Timeout"] = "42",
            })
            .Build();

        var services = new ServiceCollection();

        // Act
        services.AddHttpClientIntegration<IWeatherClient, WeatherClient, WeatherSettings>(
            configuration.GetSection("Weather"));

        // Assert
        using ServiceProvider provider = services.BuildServiceProvider();
        var client = (WeatherClient)provider.GetRequiredService<IWeatherClient>();
        client.Client.BaseAddress.Should().Be(new Uri("https://weather.example.com/api/"));
        client.Client.Timeout.Should().Be(TimeSpan.FromSeconds(42));
    }

    /// <summary>
    /// Verifies that the scoped and transient handler registrations use the expected lifetimes
    /// and return the same collection for chaining.
    /// </summary>
    [Fact]
    public void HttpMessageHandlerRegistrations_ShouldUseExpectedLifetimes()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        IServiceCollection scopedResult = services.AddScopedHttpMessageHandler<TestHandler>();
        IServiceCollection transientResult = services.AddTransientHttpMessageHandler<TestHandler>();

        // Assert
        scopedResult.Should().BeSameAs(services);
        transientResult.Should().BeSameAs(services);
        services.Should().Contain(
            descriptor => descriptor.ServiceType == typeof(TestHandler)
                && descriptor.Lifetime == ServiceLifetime.Scoped);
        services.Should().Contain(
            descriptor => descriptor.ServiceType == typeof(TestHandler)
                && descriptor.Lifetime == ServiceLifetime.Transient);
    }

    /// <summary>
    /// A client interface used by the typed client registration.
    /// </summary>
    public interface IWeatherClient
    {
        /// <summary>
        /// Gets the underlying configured HTTP client.
        /// </summary>
        HttpClient Client { get; }
    }

    /// <summary>
    /// A typed client used by the typed client registration.
    /// </summary>
    public sealed class WeatherClient : IWeatherClient
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WeatherClient"/> class.
        /// </summary>
        /// <param name="client">The configured HTTP client.</param>
        public WeatherClient(HttpClient client)
        {
            Client = client;
        }

        /// <inheritdoc/>
        public HttpClient Client { get; }
    }

    /// <summary>
    /// The settings bound by the typed client registration.
    /// </summary>
    public sealed class WeatherSettings : IIntegrationSettings
    {
        /// <inheritdoc/>
        public Uri BaseUrl { get; set; } = new("https://localhost/");

        /// <inheritdoc/>
        public bool UseProxy { get; set; }

        /// <inheritdoc/>
        public double Timeout { get; set; }
    }

    /// <summary>
    /// A delegating handler used by the lifetime tests.
    /// </summary>
    public sealed class TestHandler : DelegatingHandler
    {
        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => base.SendAsync(request, cancellationToken);
    }
}
