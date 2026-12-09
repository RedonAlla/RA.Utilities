using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Integrations.DelegatingHandlers;
using RA.Utilities.Integrations.Extensions;

namespace RA.Utilities.Integrations.Tests.Extensions;

/// <summary>
/// Contains unit tests for the <see cref="RA.Utilities.Integrations.Extensions.HttpClientBuilderExtensions"/> class.
/// </summary>
public class HttpClientBuilderExtensionsTests
{
    /// <summary>
    /// Verifies that both handlers can be chained and are resolved into the client pipeline.
    /// </summary>
    [Fact]
    public async Task AddHandlers_ShouldRegisterBothHandlersInPipeline()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddHttpContextAccessor();
        services.AddLogging();
        services.AddTransientHttpMessageHandler<InternalHeadersForwardHandler>();
        services.AddTransientHttpMessageHandler<LoggingHandler>();

        IHttpClientBuilder builder = services
            .AddHttpClient("integration")
            .ConfigurePrimaryHttpMessageHandler(() => new StubHandler());

        // Act
        IHttpClientBuilder result = builder
            .AddInternalHeadersForwardingHandler()
            .AddLoggingHandler();

        // Assert
        result.Should().BeSameAs(builder);

        using ServiceProvider provider = services.BuildServiceProvider();
        HttpClient client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("integration");
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/items");
        using HttpResponseMessage response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    /// <summary>
    /// A primary handler that short-circuits the request so no network call is made.
    /// </summary>
    private sealed class StubHandler : HttpMessageHandler
    {
        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { RequestMessage = request });
    }
}
