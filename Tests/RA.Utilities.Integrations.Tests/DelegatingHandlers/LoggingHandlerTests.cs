using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using RA.Utilities.Integrations.DelegatingHandlers;
using RA.Utilities.Logging.Shared.Models.HttpLog;

namespace RA.Utilities.Integrations.Tests.DelegatingHandlers;

/// <summary>
/// Contains unit tests for the <see cref="LoggingHandler"/> class.
/// </summary>
public class LoggingHandlerTests
{
    /// <summary>
    /// Verifies that a null logger is rejected.
    /// </summary>
    [Fact]
    public void Constructor_WithNullLogger_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new LoggingHandler(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("logger");
    }

    /// <summary>
    /// Verifies that the request and response are logged with their payloads, headers and bodies.
    /// </summary>
    [Fact]
    public async Task SendAsync_ShouldLogRequestAndResponse()
    {
        // Arrange
        var logger = new RecordingLogger();
        using var response = new HttpResponseMessage(HttpStatusCode.Accepted)
        {
            Content = new StringContent("""{"status":"ok"}""", Encoding.UTF8, "application/json"),
        };
        response.Headers.Add("x-response", "value");
        var inner = new StubHandler { Response = response };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.example.com/orders?page=2")
        {
            Content = new StringContent("""{"id":1}""", Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("x-trace", "abc");

        // Act
        using HttpResponseMessage result = await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.Accepted);

        LogEntry requestEntry = logger.Entries.Single(
            entry => entry.Message.StartsWith("HttpClient Request", StringComparison.Ordinal));
        requestEntry.Level.Should().Be(LogLevel.Information);

        HttpRequestLogTemplate requestTemplate = requestEntry.Payload.Should().ContainSingle().Which.Should().BeOfType<HttpRequestLogTemplate>().Subject;
        requestTemplate.Scheme.Should().Be("https");
        requestTemplate.Host.Should().Be("api.example.com");
        requestTemplate.Method.Should().Be("POST");
        requestTemplate.Path.Should().Be("https://api.example.com/orders?page=2");
        requestTemplate.QueryString.Should().Be("?page=2");
        requestTemplate.RemoteAddress.Should().BeEmpty();
        requestTemplate.RequestHeaders.Should().ContainKey("x-trace").WhoseValue.Should().Be("abc");
        JsonElement requestBody = requestTemplate.RequestBody.Should().BeOfType<JsonElement>().Subject;
        requestBody.GetProperty("id").GetInt32().Should().Be(1);

        LogEntry responseEntry = logger.Entries.Single(
            entry => entry.Message.StartsWith("HttpClient Response", StringComparison.Ordinal));
        responseEntry.Level.Should().Be(LogLevel.Information);

        HttpResponseLogTemplate responseTemplate = responseEntry.Payload.Should().ContainSingle().Which.Should().BeOfType<HttpResponseLogTemplate>().Subject;
        responseTemplate.StatusCode.Should().Be((int)HttpStatusCode.Accepted);
        responseTemplate.ResponseHeaders.Should().ContainKey("x-response").WhoseValue.Should().Be("value");
        responseTemplate.Duration.Should().EndWith(" ms");
        JsonElement responseBody = responseTemplate.ResponseBody.Should().BeOfType<JsonElement>().Subject;
        responseBody.GetProperty("status").GetString().Should().Be("ok");
    }

    /// <summary>
    /// Verifies that a non-JSON body is logged as a string and a warning is emitted.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithNonJsonBody_ShouldLogStringBodyAndWarning()
    {
        // Arrange
        var logger = new RecordingLogger();
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("plain response", Encoding.UTF8, "text/plain"),
        };
        var inner = new StubHandler { Response = response };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/text")
        {
            Content = new StringContent("plain request", Encoding.UTF8, "text/plain"),
        };

        // Act
        await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        HttpRequestLogTemplate requestTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Request", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpRequestLogTemplate>().Subject;
        requestTemplate.RequestBody.Should().Be("plain request");

        HttpResponseLogTemplate responseTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Response", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpResponseLogTemplate>().Subject;
        responseTemplate.ResponseBody.Should().Be("plain response");

        logger.Entries.Where(entry => entry.Level == LogLevel.Warning)
            .Should().HaveCount(2)
            .And.OnlyContain(entry => entry.Exception is JsonException);
    }

    /// <summary>
    /// Verifies that missing content is logged as a null body and a response without a request
    /// message logs a null path.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithoutContent_ShouldLogNullBodies()
    {
        // Arrange
        var logger = new RecordingLogger();
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        var inner = new StubHandler { Response = response, AttachRequestMessage = false };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/empty");

        // Act
        await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        HttpRequestLogTemplate requestTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Request", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpRequestLogTemplate>().Subject;
        requestTemplate.RequestBody.Should().BeNull();

        HttpResponseLogTemplate responseTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Response", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpResponseLogTemplate>().Subject;
        responseTemplate.ResponseBody.Should().BeNull();
        responseTemplate.Path.Should().BeNull();
    }

    /// <summary>
    /// Verifies that an empty body is logged as a null body.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithEmptyContent_ShouldLogNullBodies()
    {
        // Arrange
        var logger = new RecordingLogger();
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(string.Empty, Encoding.UTF8, "application/json"),
        };
        var inner = new StubHandler { Response = response };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.example.com/empty")
        {
            Content = new StringContent(string.Empty, Encoding.UTF8, "application/json"),
        };

        // Act
        await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        HttpRequestLogTemplate requestTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Request", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpRequestLogTemplate>().Subject;
        requestTemplate.RequestBody.Should().BeNull();

        HttpResponseLogTemplate responseTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Response", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpResponseLogTemplate>().Subject;
        responseTemplate.ResponseBody.Should().BeNull();
    }

    /// <summary>
    /// Verifies that the handler returns early without logging when information-level logging is disabled.
    /// </summary>
    [Fact]
    public async Task SendAsync_WhenInformationLoggingIsDisabled_ShouldReturnResponseWithoutLogging()
    {
        // Arrange
        var logger = new RecordingLogger { Enabled = false };
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        var inner = new StubHandler { Response = response };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/quiet");

        // Act
        using HttpResponseMessage result = await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        logger.Entries.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that a call exceeding the warning threshold logs a slow-call warning with the
    /// method and URL.
    /// </summary>
    [Fact]
    public async Task SendAsync_WhenCallExceedsWarningThreshold_ShouldLogSlowCallWarning()
    {
        // Arrange
        double originalThreshold = LoggingHandler.WarningThresholdMilliseconds;
        try
        {
            LoggingHandler.WarningThresholdMilliseconds = -1;
            var logger = new RecordingLogger();
            using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
            var inner = new StubHandler { Response = response };
            using var handler = new LoggingHandler(logger) { InnerHandler = inner };
            using var invoker = new HttpMessageInvoker(handler);
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/slow?page=3");

            // Act
            await invoker.SendAsync(request, CancellationToken.None);

            // Assert
            LogEntry warning = logger.Entries.Single(entry => entry.Level == LogLevel.Warning);
            warning.Message.Should().StartWith("HttpClient call to GET");
            warning.Payload[0].Should().Be("GET");
            warning.Payload[1].Should().BeOfType<string>().Which.Should().Contain("api.example.com/slow");
        }
        finally
        {
            LoggingHandler.WarningThresholdMilliseconds = originalThreshold;
        }
    }

    /// <summary>
    /// Verifies that a request without a URI logs null scheme, host, path and query string values.
    /// </summary>
    [Fact]
    public async Task SendAsync_WithoutRequestUri_ShouldLogNullUriFields()
    {
        // Arrange
        var logger = new RecordingLogger();
        using var response = new HttpResponseMessage(HttpStatusCode.OK);
        var inner = new StubHandler { Response = response };
        using var handler = new LoggingHandler(logger) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Get, (Uri?)null);

        // Act
        await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        HttpRequestLogTemplate requestTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Request", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpRequestLogTemplate>().Subject;
        requestTemplate.Scheme.Should().BeNull();
        requestTemplate.Host.Should().BeNull();
        requestTemplate.Path.Should().BeNull();
        requestTemplate.QueryString.Should().BeNull();

        HttpResponseLogTemplate responseTemplate = logger.Entries
            .Single(entry => entry.Message.StartsWith("HttpClient Response", StringComparison.Ordinal))
            .Payload.Should().ContainSingle().Which.Should().BeOfType<HttpResponseLogTemplate>().Subject;
        responseTemplate.Path.Should().BeNull();
    }

    /// <summary>
    /// An <see cref="ILogger{TCategoryName}"/> that records every entry with its structured payload.
    /// </summary>
    private sealed class RecordingLogger : ILogger<LoggingHandler>
    {
        public bool Enabled { get; set; } = true;

        public List<LogEntry> Entries { get; } = [];

        /// <inheritdoc/>
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        /// <inheritdoc/>
        public bool IsEnabled(LogLevel logLevel) => Enabled;

        /// <inheritdoc/>
        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            var values = (IReadOnlyList<KeyValuePair<string, object?>>)state!;

            Entries.Add(new LogEntry(
                logLevel,
                formatter(state, exception),
                exception,
                values.Where(value => value.Key != "{OriginalFormat}").Select(value => value.Value).ToArray()));
        }
    }

    /// <summary>
    /// A captured log entry.
    /// </summary>
    /// <param name="Level">The entry level.</param>
    /// <param name="Message">The formatted message.</param>
    /// <param name="Exception">The associated exception, if any.</param>
    /// <param name="Payload">The structured log arguments, excluding the original format.</param>
    private sealed record LogEntry(LogLevel Level, string Message, Exception? Exception, IReadOnlyList<object?> Payload);

    /// <summary>
    /// An inner handler that returns a canned response and records the request on it.
    /// </summary>
    private sealed class StubHandler : HttpMessageHandler
    {
        public HttpResponseMessage Response { get; init; } = new(HttpStatusCode.OK);

        public bool AttachRequestMessage { get; init; } = true;

        /// <inheritdoc/>
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (AttachRequestMessage)
            {
                Response.RequestMessage = request;
            }

            return Task.FromResult(Response);
        }
    }
}
