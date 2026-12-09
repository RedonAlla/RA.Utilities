using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IO;
using RA.Utilities.Api.Middlewares;
using RA.Utilities.Api.Options;
using RA.Utilities.Logging.Shared.Models.HttpLog;

namespace RA.Utilities.Tests.RA.Utilities.Api.Middlewares;

/// <summary>
/// Contains unit tests for the <see cref="LoggingMiddleware"/> class.
/// </summary>
public class LoggingMiddlewareTests
{
    private static LoggingMiddleware CreateMiddleware(
        TestLogger<LoggingMiddleware> logger,
        HttpLoggingOptions? options = null)
    {
        options ??= new HttpLoggingOptions();
        return new LoggingMiddleware(logger, new RecyclableMemoryStreamManager(), Options.Create(options));
    }

    private static DefaultHttpContext CreateContext(string body = "", string path = "/api/orders")
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "POST";
        context.Request.Path = path;
        context.Request.Scheme = "https";
        context.Request.Host = new HostString("example.com");
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        context.Response.Body = new MemoryStream();
        context.Connection.RemoteIpAddress = IPAddress.Loopback;
        return context;
    }

    private static string GetResponseBody(DefaultHttpContext context)
    {
        MemoryStream stream = context.Response.Body.Should().BeOfType<MemoryStream>().Subject;
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static T GetSingleArgument<T>(TestLogger<LoggingMiddleware> logger) =>
        logger.ArgumentSets.SelectMany(arguments => arguments).OfType<T>().Single();

    [Fact]
    public void Constructor_WithNullArguments_ShouldThrow()
    {
        // Act
        Action[] acts =
        [
            () => _ = new LoggingMiddleware(null!, new RecyclableMemoryStreamManager(), Options.Create(new HttpLoggingOptions())),
            () => _ = new LoggingMiddleware(new TestLogger<LoggingMiddleware>(), null!, Options.Create(new HttpLoggingOptions())),
            () => _ = new LoggingMiddleware(new TestLogger<LoggingMiddleware>(), new RecyclableMemoryStreamManager(), null!),
        ];

        // Assert
        acts.Should().AllSatisfy(act => act.Should().Throw<ArgumentNullException>());
    }

    [Fact]
    public async Task InvokeAsync_WithIgnoredPath_ShouldCallNextWithoutLogging()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        var options = new HttpLoggingOptions();
        options.PathsToIgnore.Add("/health");
        LoggingMiddleware middleware = CreateMiddleware(logger, options);
        DefaultHttpContext context = CreateContext(path: "/health/ready");
        bool nextCalled = false;

        // Act
        await middleware.InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        // Assert
        nextCalled.Should().BeTrue();
        logger.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task InvokeAsync_WhenInformationLoggingDisabled_ShouldStillForwardResponse()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>(enabled: false);
        LoggingMiddleware middleware = CreateMiddleware(logger);
        DefaultHttpContext context = CreateContext(body: "ping");

        // Act
        await middleware.InvokeAsync(context, ctx => ctx.Response.WriteAsync("pong"));

        // Assert
        logger.Messages.Should().BeEmpty();
        GetResponseBody(context).Should().Be("pong");
    }

    [Fact]
    public async Task InvokeAsync_WithJsonBodies_ShouldLogDeserializedPayloads()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger);
        DefaultHttpContext context = CreateContext(body: """{"name":"order"}""");

        // Act
        await middleware.InvokeAsync(context, ctx =>
        {
            ctx.Response.StatusCode = StatusCodes.Status201Created;
            return ctx.Response.WriteAsync("""{"ok":true}""");
        });

        // Assert
        HttpRequestLogTemplate requestLog = GetSingleArgument<HttpRequestLogTemplate>(logger);
        requestLog.Method.Should().Be("POST");
        requestLog.RequestBody.Should().BeOfType<JsonElement>()
            .Which.ValueKind.Should().Be(JsonValueKind.Object);

        HttpResponseLogTemplate responseLog = GetSingleArgument<HttpResponseLogTemplate>(logger);
        responseLog.StatusCode.Should().Be(StatusCodes.Status201Created);
        responseLog.ResponseBody.Should().BeOfType<JsonElement>();

        GetResponseBody(context).Should().Be("""{"ok":true}""");
    }

    [Fact]
    public async Task InvokeAsync_WithEmptyRequestBody_ShouldLogNullBody()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger);
        DefaultHttpContext context = CreateContext();
        context.Connection.RemoteIpAddress = null;

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        GetSingleArgument<HttpRequestLogTemplate>(logger).RequestBody.Should().BeNull();
    }

    [Fact]
    public async Task InvokeAsync_WithOversizedRequestBody_ShouldLogTruncationPlaceholder()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger, new HttpLoggingOptions { MaxBodyLogLength = 4 });
        DefaultHttpContext context = CreateContext(body: "0123456789");

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        GetSingleArgument<HttpRequestLogTemplate>(logger).RequestBody
            .Should().Be("[Body larger than 4 bytes. Truncated.]");
    }

    [Fact]
    public async Task InvokeAsync_WithWhitespaceRequestBody_ShouldLogNullBody()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger);
        DefaultHttpContext context = CreateContext(body: "   ");

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        GetSingleArgument<HttpRequestLogTemplate>(logger).RequestBody.Should().BeNull();
    }

    [Fact]
    public async Task InvokeAsync_WithNonJsonRequestBody_ShouldFallBackToString()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger);
        DefaultHttpContext context = CreateContext(body: "plain text");

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        GetSingleArgument<HttpRequestLogTemplate>(logger).RequestBody.Should().Be("plain text");
    }

    [Fact]
    public async Task InvokeAsync_WithExcludedHeaders_ShouldFilterRequestAndResponseHeaders()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        var options = new HttpLoggingOptions();
        options.ExcludedHeaders.Add("x-secret");
        LoggingMiddleware middleware = CreateMiddleware(logger, options);
        DefaultHttpContext context = CreateContext();
        context.Request.Headers["x-secret"] = "request-secret";
        context.Request.Headers["x-visible"] = "request-visible";

        // Act
        await middleware.InvokeAsync(context, ctx =>
        {
            ctx.Response.Headers["x-secret"] = "response-secret";
            ctx.Response.Headers["x-visible"] = "response-visible";
            return Task.CompletedTask;
        });

        // Assert
        HttpRequestLogTemplate requestLog = GetSingleArgument<HttpRequestLogTemplate>(logger);
        requestLog.RequestHeaders.Should().ContainKey("x-visible").And.NotContainKey("x-secret");

        HttpResponseLogTemplate responseLog = GetSingleArgument<HttpResponseLogTemplate>(logger);
        responseLog.ResponseHeaders.Should().ContainKey("x-visible").And.NotContainKey("x-secret");
    }

    [Fact]
    public async Task InvokeAsync_WithOversizedResponseBody_ShouldLogPlaceholderAndForwardFullBody()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger, new HttpLoggingOptions { MaxBodyLogLength = 4 });
        DefaultHttpContext context = CreateContext();
        string largeBody = new('r', 10);

        // Act
        await middleware.InvokeAsync(context, ctx => ctx.Response.WriteAsync(largeBody));

        // Assert
        GetSingleArgument<HttpResponseLogTemplate>(logger).ResponseBody
            .Should().Be("[Body larger than 4 bytes. Truncated.]");
        GetResponseBody(context).Should().Be(largeBody);
    }

    [Fact]
    public async Task InvokeAsync_WhenRequestExceedsWarningThreshold_ShouldLogWarning()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger, new HttpLoggingOptions { WarningThresholdMilliseconds = 1 });
        DefaultHttpContext context = CreateContext();

        // Act
        await middleware.InvokeAsync(context, async _ => await Task.Delay(50));

        // Assert
        logger.Messages.Should().Contain(message => message.Contains("took too long", StringComparison.Ordinal));
    }

    [Fact]
    public async Task InvokeAsync_WhenRequestWithinWarningThreshold_ShouldNotLogWarning()
    {
        // Arrange
        var logger = new TestLogger<LoggingMiddleware>();
        LoggingMiddleware middleware = CreateMiddleware(logger, new HttpLoggingOptions { WarningThresholdMilliseconds = 60_000 });
        DefaultHttpContext context = CreateContext();

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        logger.Messages.Should().NotContain(message => message.Contains("took too long", StringComparison.Ordinal));
    }

    private sealed class TestLogger<T> : ILogger<T>
    {
        private readonly bool _enabled;

        public TestLogger(bool enabled = true) => _enabled = enabled;

        public List<string> Messages { get; } = [];

        public List<IReadOnlyList<object?>> ArgumentSets { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => _enabled;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Messages.Add(formatter(state, exception));

            if (state is IEnumerable<KeyValuePair<string, object?>> values)
                ArgumentSets.Add([.. values.Select(pair => pair.Value)]);
        }
    }
}
