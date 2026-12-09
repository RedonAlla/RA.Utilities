using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Behaviors;
using RA.Utilities.Feature.Models;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Behaviors;

/// <summary>
/// Contains tests for <see cref="LoggingBehavior{TRequest, TResponse}"/> and
/// <see cref="LoggingBehavior{TRequest}"/>.
/// </summary>
public class LoggingBehaviorTests
{
    /// <summary>
    /// Verifies that the response behavior invokes the next delegate and returns its response.
    /// </summary>
    [Fact]
    public async Task ResponseBehavior_ShouldInvokeNext_AndReturnResponse()
    {
        // Arrange
        var behavior = new LoggingBehavior<LoggingRequest, string>(
            NullLogger<LoggingBehavior<LoggingRequest, string>>.Instance);
        bool invoked = false;

        // Act
        string result = await behavior.HandleAsync(
            new LoggingRequest("hello"),
            () =>
            {
                invoked = true;
                return Task.FromResult("pong");
            },
            CancellationToken.None);

        // Assert
        invoked.Should().BeTrue();
        result.Should().Be("pong");
    }

    /// <summary>
    /// Verifies that the response behavior forwards the pipeline context to the next delegate.
    /// </summary>
    [Fact]
    public async Task ResponseBehavior_WithContext_ShouldPassContextToNext()
    {
        // Arrange
        var behavior = new LoggingBehavior<LoggingRequest, string>(
            NullLogger<LoggingBehavior<LoggingRequest, string>>.Instance);
        var context = new PipelineContext<LoggingContext>();
        PipelineContext<LoggingContext>? observed = null;

        // Act
        string result = await behavior.HandleAsync(
            new LoggingRequest("hello"),
            received =>
            {
                observed = received;
                return Task.FromResult("ctx");
            },
            context,
            CancellationToken.None);

        // Assert
        observed.Should().BeSameAs(context);
        result.Should().Be("ctx");
    }

    /// <summary>
    /// Verifies that the void behavior invokes the next delegate.
    /// </summary>
    [Fact]
    public async Task VoidBehavior_ShouldInvokeNext()
    {
        // Arrange
        var behavior = new LoggingBehavior<LoggingVoidRequest>(
            NullLogger<LoggingBehavior<LoggingVoidRequest>>.Instance);
        bool invoked = false;

        // Act
        await behavior.HandleAsync(
            new LoggingVoidRequest(),
            () =>
            {
                invoked = true;
                return Task.CompletedTask;
            },
            CancellationToken.None);

        // Assert
        invoked.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that the void behavior forwards the pipeline context to the next delegate.
    /// </summary>
    [Fact]
    public async Task VoidBehavior_WithContext_ShouldPassContextToNext()
    {
        // Arrange
        var behavior = new LoggingBehavior<LoggingVoidRequest>(
            NullLogger<LoggingBehavior<LoggingVoidRequest>>.Instance);
        var context = new PipelineContext<LoggingContext>();
        PipelineContext<LoggingContext>? observed = null;

        // Act
        await behavior.HandleAsync(
            new LoggingVoidRequest(),
            received =>
            {
                observed = received;
                return Task.CompletedTask;
            },
            context,
            CancellationToken.None);

        // Assert
        observed.Should().BeSameAs(context);
    }

    /// <summary>
    /// Verifies that both behaviors reject a null logger.
    /// </summary>
    [Fact]
    public void NullLogger_ShouldThrowArgumentNullException()
    {
        // Act
        Action createResponseBehavior = () => _ = new LoggingBehavior<LoggingRequest, string>(null!);
        Action createVoidBehavior = () => _ = new LoggingBehavior<LoggingVoidRequest>(null!);

        // Assert
        createResponseBehavior.Should().Throw<ArgumentNullException>().WithParameterName("logger");
        createVoidBehavior.Should().Throw<ArgumentNullException>().WithParameterName("logger");
    }
}

/// <summary>
/// A request with a response used by the logging behavior tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record LoggingRequest(string Value) : IRequest<string>;

/// <summary>
/// A request without a response used by the logging behavior tests.
/// </summary>
public sealed record LoggingVoidRequest : IRequest;

/// <summary>
/// A handler used by the logging behavior tests.
/// </summary>
public sealed class LoggingRequestHandler : IRequestHandler<LoggingRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(LoggingRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(request.Value);
}

/// <summary>
/// A handler used by the logging behavior tests.
/// </summary>
public sealed class LoggingVoidRequestHandler : IRequestHandler<LoggingVoidRequest>
{
    /// <inheritdoc/>
    public Task HandleAsync(LoggingVoidRequest request, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}

/// <summary>
/// A pipeline context type used by the logging behavior tests.
/// </summary>
public sealed class LoggingContext
{
    /// <summary>
    /// Gets or sets the correlation identifier.
    /// </summary>
    public string? CorrelationId { get; set; }
}
