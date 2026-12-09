using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Models;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Abstractions;

/// <summary>
/// Verifies the default interface implementations that adapt context-aware calls to the
/// non-context members, so implementations only need to provide the non-context methods.
/// </summary>
public class DefaultInterfaceMemberTests
{
    /// <summary>
    /// Verifies that the response handler's default context method delegates to the non-context method.
    /// </summary>
    [Fact]
    public async Task RequestHandlerWithResponse_DefaultContextMethod_ShouldDelegate()
    {
        // Arrange
        IRequestHandler<LegacyRequest, string> handler = new MinimalResponseHandler();

        // Act
        string result = await handler.HandleAsync(
            new LegacyRequest("x"),
            new PipelineContext<LegacyContext>(),
            CancellationToken.None);

        // Assert
        result.Should().Be("legacy:x");
    }

    /// <summary>
    /// Verifies that the void handler's default context method delegates to the non-context method.
    /// </summary>
    [Fact]
    public async Task VoidRequestHandler_DefaultContextMethod_ShouldDelegate()
    {
        // Arrange
        var handler = new MinimalVoidHandler();
        IRequestHandler<LegacyVoidRequest> requestHandler = handler;

        // Act
        await requestHandler.HandleAsync(
            new LegacyVoidRequest(),
            new PipelineContext<LegacyContext>(),
            CancellationToken.None);

        // Assert
        handler.Handled.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that the notification handler's default context method delegates to the non-context method.
    /// </summary>
    [Fact]
    public async Task NotificationHandler_DefaultContextMethod_ShouldDelegate()
    {
        // Arrange
        var handler = new MinimalNotificationHandler();
        INotificationHandler<LegacyNotification> notificationHandler = handler;

        // Act
        await notificationHandler.HandleAsync(
            new LegacyNotification(),
            new PipelineContext<LegacyContext>(),
            CancellationToken.None);

        // Assert
        handler.Handled.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that the void pipeline behavior's default context method adapts the context delegate.
    /// </summary>
    [Fact]
    public async Task VoidPipelineBehavior_DefaultContextMethod_ShouldAdaptDelegate()
    {
        // Arrange
        IPipelineBehavior<LegacyVoidRequest> behavior = new MinimalBehavior();
        var context = new PipelineContext<LegacyContext>();
        PipelineContext<LegacyContext>? observed = null;

        // Act
        await behavior.HandleAsync(
            new LegacyVoidRequest(),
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
    /// Verifies that the response pipeline behavior's default context method adapts the context delegate.
    /// </summary>
    [Fact]
    public async Task ResponsePipelineBehavior_DefaultContextMethod_ShouldAdaptDelegate()
    {
        // Arrange
        IPipelineBehavior<LegacyRequest, string> behavior = new MinimalResponseBehavior();
        var context = new PipelineContext<LegacyContext>();

        // Act
        string result = await behavior.HandleAsync(
            new LegacyRequest("x"),
            _ => Task.FromResult("from-context"),
            context,
            CancellationToken.None);

        // Assert
        result.Should().Be("from-context");
    }

    /// <summary>
    /// Verifies that the notification behavior's default context method adapts the context delegate.
    /// </summary>
    [Fact]
    public async Task NotificationBehavior_DefaultContextMethod_ShouldAdaptDelegate()
    {
        // Arrange
        INotificationBehavior<LegacyNotification> behavior = new MinimalNotificationBehavior();
        var context = new PipelineContext<LegacyContext>();
        bool invoked = false;

        // Act
        await behavior.HandleAsync(
            new LegacyNotification(),
            _ =>
            {
                invoked = true;
                return Task.CompletedTask;
            },
            context,
            CancellationToken.None);

        // Assert
        invoked.Should().BeTrue();
    }
}

/// <summary>
/// A request with a response used by the default interface member tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record LegacyRequest(string Value) : IRequest<string>;

/// <summary>
/// A request without a response used by the default interface member tests.
/// </summary>
public sealed record LegacyVoidRequest : IRequest;

/// <summary>
/// A notification used by the default interface member tests.
/// </summary>
public sealed record LegacyNotification : INotification;

/// <summary>
/// A pipeline context type used by the default interface member tests.
/// </summary>
public sealed class LegacyContext
{
    /// <summary>
    /// Gets or sets the correlation identifier.
    /// </summary>
    public string? CorrelationId { get; set; }
}

/// <summary>
/// A response handler that only implements the non-context member.
/// </summary>
public sealed class MinimalResponseHandler : IRequestHandler<LegacyRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(LegacyRequest request, CancellationToken cancellationToken) =>
        Task.FromResult($"legacy:{request.Value}");
}

/// <summary>
/// A void handler that only implements the non-context member.
/// </summary>
public sealed class MinimalVoidHandler : IRequestHandler<LegacyVoidRequest>
{
    /// <summary>
    /// Gets a value indicating whether the non-context member was invoked.
    /// </summary>
    public bool Handled { get; private set; }

    /// <inheritdoc/>
    public Task HandleAsync(LegacyVoidRequest request, CancellationToken cancellationToken)
    {
        Handled = true;
        return Task.CompletedTask;
    }
}

/// <summary>
/// A notification handler that only implements the non-context member.
/// </summary>
public sealed class MinimalNotificationHandler : INotificationHandler<LegacyNotification>
{
    /// <summary>
    /// Gets a value indicating whether the non-context member was invoked.
    /// </summary>
    public bool Handled { get; private set; }

    /// <inheritdoc/>
    public Task HandleAsync(LegacyNotification notification, CancellationToken cancellationToken)
    {
        Handled = true;
        return Task.CompletedTask;
    }
}

/// <summary>
/// A void pipeline behavior that only implements the non-context member.
/// </summary>
public sealed class MinimalBehavior : IPipelineBehavior<LegacyVoidRequest>
{
    /// <inheritdoc/>
    public Task HandleAsync(LegacyVoidRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken) =>
        next();
}

/// <summary>
/// A response pipeline behavior that only implements the non-context member.
/// </summary>
public sealed class MinimalResponseBehavior : IPipelineBehavior<LegacyRequest, string>
{
    /// <inheritdoc/>
    public Task<string> HandleAsync(LegacyRequest request, RequestHandlerDelegate<string> next, CancellationToken cancellationToken) =>
        next();
}

/// <summary>
/// A notification behavior that only implements the non-context member.
/// </summary>
public sealed class MinimalNotificationBehavior : INotificationBehavior<LegacyNotification>
{
    /// <inheritdoc/>
    public Task HandleAsync(LegacyNotification notification, NotificationHandlerDelegate next, CancellationToken cancellationToken) =>
        next();
}
