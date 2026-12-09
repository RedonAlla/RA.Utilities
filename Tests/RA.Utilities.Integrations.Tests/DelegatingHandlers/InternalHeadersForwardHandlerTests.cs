using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using RA.Utilities.Core.Constants;
using RA.Utilities.Integrations.DelegatingHandlers;

namespace RA.Utilities.Integrations.Tests.DelegatingHandlers;

/// <summary>
/// Contains unit tests for the <see cref="InternalHeadersForwardHandler"/> class.
/// </summary>
public class InternalHeadersForwardHandlerTests
{
    /// <summary>
    /// Verifies that a null context accessor is rejected.
    /// </summary>
    [Fact]
    public void Constructor_WithNullAccessor_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new InternalHeadersForwardHandler(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("httpContextAccessor");
    }

    /// <summary>
    /// Verifies that the Authorization and x-request-id headers from the current request are forwarded.
    /// </summary>
    [Fact]
    public async Task SendAsync_ShouldForwardAuthorizationAndRequestIdHeaders()
    {
        // Arrange
        DefaultHttpContext httpContext = new();
        httpContext.Request.Headers.Authorization = "Bearer token";
        httpContext.Request.Headers[HeaderParameters.XRequestId] = "request-42";
        TestHandler handler = CreateHandler(new HttpContextAccessor { HttpContext = httpContext });

        // Act
        using HttpResponseMessage response = await InvokeAsync(handler);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        handler.Inner.Request.Should().NotBeNull();
        handler.Inner.Request.Headers.GetValues(HeaderParameters.Authorization)
            .Should().ContainSingle().Which.Should().Be("Bearer token");
        handler.Inner.Request.Headers.GetValues(HeaderParameters.XRequestId)
            .Should().ContainSingle().Which.Should().Be("request-42");
    }

    /// <summary>
    /// Verifies that an empty x-request-id header is forwarded when the incoming request has none.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithoutRequestIdHeader_ShouldForwardEmptyRequestIdHeader()
    {
        // Arrange
        DefaultHttpContext httpContext = new() { TraceIdentifier = "trace-7" };
        TestHandler handler = CreateHandler(new HttpContextAccessor { HttpContext = httpContext });

        // Act
        await InvokeAsync(handler);

        // Assert
        handler.Inner.Request!.Headers.GetValues(HeaderParameters.XRequestId)
            .Should().ContainSingle().Which.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that a missing <see cref="HttpContext"/> does not throw and forwards empty headers.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithoutHttpContext_ShouldNotThrowAndForwardEmptyHeaders()
    {
        // Arrange
        TestHandler handler = CreateHandler(new HttpContextAccessor { HttpContext = null });

        // Act
        using HttpResponseMessage response = await InvokeAsync(handler);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        handler.Inner.Request!.Headers.GetValues(HeaderParameters.Authorization)
            .Should().ContainSingle().Which.Should().BeEmpty();
        handler.Inner.Request.Headers.GetValues(HeaderParameters.XRequestId)
            .Should().ContainSingle().Which.Should().BeEmpty();
    }

    /// <summary>
    /// Creates the handler under test wired to a capturing inner handler.
    /// </summary>
    /// <param name="accessor">The context accessor to inject.</param>
    /// <returns>The configured handler.</returns>
    private static TestHandler CreateHandler(IHttpContextAccessor accessor) =>
        new(new InternalHeadersForwardHandler(accessor));

    /// <summary>
    /// Sends a GET request through the handler under test.
    /// </summary>
    /// <param name="handler">The handler chain.</param>
    /// <returns>The response.</returns>
    private static async Task<HttpResponseMessage> InvokeAsync(TestHandler handler)
    {
        using var invoker = new HttpMessageInvoker(handler.Handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://internal.example.com/api");

        return await invoker.SendAsync(request, CancellationToken.None);
    }

    /// <summary>
    /// Owns the handler under test and the inner handler that captures the outgoing request.
    /// </summary>
    private sealed class TestHandler
    {
        public TestHandler(InternalHeadersForwardHandler handler)
        {
            Handler = handler;
            Handler.InnerHandler = Inner;
        }

        public InternalHeadersForwardHandler Handler { get; }

        public CapturingHandler Inner { get; } = new();
    }

    /// <summary>
    /// An inner handler that records the request and returns an empty OK response.
    /// </summary>
    private sealed class CapturingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { RequestMessage = request });
        }
    }
}
