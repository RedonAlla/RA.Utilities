using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using RA.Utilities.Api.Middlewares;
using RA.Utilities.Logging.Shared.Constants;

namespace RA.Utilities.Tests.RA.Utilities.Api.Middlewares;

/// <summary>
/// Contains unit tests for the <see cref="ContextLoggingMiddleware"/> class.
/// </summary>
public class ContextLoggingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WithoutRequestIdHeader_ShouldUseTraceIdentifierInScope()
    {
        // Arrange
        var logger = new ScopeCapturingLogger<ContextLoggingMiddleware>();
        var middleware = new ContextLoggingMiddleware(logger);
        var context = new DefaultHttpContext { TraceIdentifier = "trace-123" };
        bool nextCalled = false;

        // Act
        await middleware.InvokeAsync(context, _ => { nextCalled = true; return Task.CompletedTask; });

        // Assert
        nextCalled.Should().BeTrue();
        Dictionary<string, object> scope = logger.Scopes.Should().ContainSingle().Subject;
        scope[LoggingConstants.XRequestId].Should().Be("trace-123");
        scope[LoggingConstants.TraceId].Should().Be("trace-123");
    }

    [Fact]
    public async Task InvokeAsync_WithRequestIdHeader_ShouldPreferHeaderValueInScope()
    {
        // Arrange
        var logger = new ScopeCapturingLogger<ContextLoggingMiddleware>();
        var middleware = new ContextLoggingMiddleware(logger);
        var context = new DefaultHttpContext { TraceIdentifier = "trace-456" };
        context.Request.Headers["x-request-id"] = "header-id";

        // Act
        await middleware.InvokeAsync(context, _ => Task.CompletedTask);

        // Assert
        Dictionary<string, object> scope = logger.Scopes.Should().ContainSingle().Subject;
        scope[LoggingConstants.XRequestId].Should().Be("header-id");
        scope[LoggingConstants.TraceId].Should().Be("trace-456");
    }

    private sealed class ScopeCapturingLogger<T> : ILogger<T>
    {
        public List<Dictionary<string, object>> Scopes { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            if (state is Dictionary<string, object> scope)
                Scopes.Add(scope);

            return null;
        }

        public bool IsEnabled(LogLevel logLevel) => false;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
        }
    }
}
