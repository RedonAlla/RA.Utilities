using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Behaviors;
using RA.Utilities.Feature.Models;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Behaviors;

/// <summary>
/// Contains tests for <see cref="NotificationLoggingBehavior{TNotification}"/>.
/// </summary>
public class NotificationLoggingBehaviorTests
{
    /// <summary>
    /// Verifies that the behavior invokes the next delegate.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ShouldInvokeNext()
    {
        // Arrange
        var behavior = new NotificationLoggingBehavior<NotificationTestEvent>(
            NullLogger<NotificationLoggingBehavior<NotificationTestEvent>>.Instance);
        bool invoked = false;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("data"),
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
    /// Verifies that the context-aware overload forwards the pipeline context to the next delegate.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WithContext_ShouldPassContextToNext()
    {
        // Arrange
        var behavior = new NotificationLoggingBehavior<NotificationTestEvent>(
            NullLogger<NotificationLoggingBehavior<NotificationTestEvent>>.Instance);
        var context = new PipelineContext<NotificationTestContext>();
        PipelineContext<NotificationTestContext>? observed = null;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("data"),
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
    /// Verifies that the behavior rejects a null logger.
    /// </summary>
    [Fact]
    public void NullLogger_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => _ = new NotificationLoggingBehavior<NotificationTestEvent>(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("logger");
    }
}

/// <summary>
/// Contains tests for <see cref="NotificationMetricsBehavior{TNotification}"/>.
/// </summary>
public class NotificationMetricsBehaviorTests
{
    /// <summary>
    /// Verifies that the behavior invokes the next delegate.
    /// </summary>
    [Fact]
    public async Task HandleAsync_ShouldInvokeNext()
    {
        // Arrange
        var behavior = new NotificationMetricsBehavior<NotificationTestEvent>(
            NullLogger<NotificationMetricsBehavior<NotificationTestEvent>>.Instance);
        bool invoked = false;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("data"),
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
    /// Verifies that the context-aware overload forwards the pipeline context to the next delegate.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WithContext_ShouldPassContextToNext()
    {
        // Arrange
        var behavior = new NotificationMetricsBehavior<NotificationTestEvent>(
            NullLogger<NotificationMetricsBehavior<NotificationTestEvent>>.Instance);
        var context = new PipelineContext<NotificationTestContext>();
        PipelineContext<NotificationTestContext>? observed = null;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("data"),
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
    /// Verifies that slow notifications complete successfully and trip the long-running warning path.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WhenNextIsSlow_ShouldCompleteAndLogWarning()
    {
        // Arrange
        var logger = new RecordingLogger<NotificationMetricsBehavior<NotificationTestEvent>>();
        var behavior = new NotificationMetricsBehavior<NotificationTestEvent>(logger);

        static async Task SlowNext() => await Task.Delay(550);

        // Act
        Func<Task> act = () => behavior.HandleAsync(new NotificationTestEvent("slow"), SlowNext, CancellationToken.None);

        // Assert
        await act.Should().NotThrowAsync();
        logger.Messages.Should().Contain(
            message => message.Contains("Long running notification", StringComparison.Ordinal)
                && message.Contains(typeof(NotificationTestEvent).Name, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that the behavior rejects a null logger.
    /// </summary>
    [Fact]
    public void NullLogger_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => _ = new NotificationMetricsBehavior<NotificationTestEvent>(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("logger");
    }
}

/// <summary>
/// Contains tests for <see cref="NotificationRetryBehavior{TNotification}"/>.
/// </summary>
public class NotificationRetryBehaviorTests
{
    /// <summary>
    /// Verifies that a successful notification is not retried.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WhenNextSucceeds_ShouldNotRetry()
    {
        // Arrange
        NotificationRetryBehavior<NotificationTestEvent> behavior = CreateBehavior();
        int attempts = 0;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("ok"),
            () =>
            {
                attempts++;
                return Task.CompletedTask;
            },
            CancellationToken.None);

        // Assert
        attempts.Should().Be(1);
    }

    /// <summary>
    /// Verifies that a failing notification is retried and succeeds on a later attempt.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WhenNextFailsOnce_ShouldRetryAndSucceed()
    {
        // Arrange
        NotificationRetryBehavior<NotificationTestEvent> behavior = CreateBehavior();
        int attempts = 0;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("transient"),
            () =>
            {
                attempts++;

                if (attempts == 1)
                {
                    throw new InvalidOperationException("transient failure");
                }

                return Task.CompletedTask;
            },
            CancellationToken.None);

        // Assert
        attempts.Should().Be(2);
    }

    /// <summary>
    /// Verifies that the original exception is rethrown after all attempts are exhausted.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WhenAllAttemptsFail_ShouldRethrow()
    {
        // Arrange
        NotificationRetryBehavior<NotificationTestEvent> behavior = CreateBehavior(maxRetries: 2);
        var error = new InvalidOperationException("permanent failure");
        int attempts = 0;

        Func<Task> act = () => behavior.HandleAsync(
            new NotificationTestEvent("faulty"),
            () =>
            {
                attempts++;
                throw error;
            },
            CancellationToken.None);

        // Act
        InvalidOperationException thrown = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;

        // Assert
        thrown.Should().BeSameAs(error);
        attempts.Should().Be(2);
    }

    /// <summary>
    /// Verifies that the context-aware overload forwards the pipeline context and runs the retry loop.
    /// </summary>
    [Fact]
    public async Task HandleAsync_WithContext_ShouldPassContextToNext()
    {
        // Arrange
        NotificationRetryBehavior<NotificationTestEvent> behavior = CreateBehavior();
        var context = new PipelineContext<NotificationTestContext>();
        PipelineContext<NotificationTestContext>? observed = null;

        // Act
        await behavior.HandleAsync(
            new NotificationTestEvent("ctx"),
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
    /// Verifies the constructor guards for a null logger and invalid retry settings.
    /// </summary>
    [Fact]
    public void InvalidConstructorArguments_ShouldThrow()
    {
        // Act
        Action nullLogger = () => _ = new NotificationRetryBehavior<NotificationTestEvent>(null!);
        Action zeroRetries = () => _ = new NotificationRetryBehavior<NotificationTestEvent>(
            NullLogger<NotificationRetryBehavior<NotificationTestEvent>>.Instance,
            maxRetries: 0);
        Action negativeDelay = () => _ = new NotificationRetryBehavior<NotificationTestEvent>(
            NullLogger<NotificationRetryBehavior<NotificationTestEvent>>.Instance,
            baseDelayMilliseconds: -1);

        // Assert
        nullLogger.Should().Throw<ArgumentNullException>().WithParameterName("logger");
        zeroRetries.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("maxRetries");
        negativeDelay.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("baseDelayMilliseconds");
    }

    private static NotificationRetryBehavior<NotificationTestEvent> CreateBehavior(int maxRetries = 3) =>
        new(
            NullLogger<NotificationRetryBehavior<NotificationTestEvent>>.Instance,
            maxRetries,
            baseDelayMilliseconds: 0);
}

/// <summary>
/// A notification used by the notification behavior tests.
/// </summary>
/// <param name="Data">The notification payload.</param>
public sealed record NotificationTestEvent(string Data) : INotification;

/// <summary>
/// A pipeline context type used by the notification behavior tests.
/// </summary>
public sealed class NotificationTestContext
{
    /// <summary>
    /// Gets or sets the correlation identifier.
    /// </summary>
    public string? CorrelationId { get; set; }
}

/// <summary>
/// A logger that records the formatted messages written to it.
/// </summary>
/// <typeparam name="TCategory">The logger category type.</typeparam>
public sealed class RecordingLogger<TCategory> : ILogger<TCategory>
{
    /// <summary>
    /// Gets the recorded messages.
    /// </summary>
    public List<string> Messages { get; } = [];

    /// <inheritdoc/>
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    /// <inheritdoc/>
    public bool IsEnabled(LogLevel logLevel) => true;

    /// <inheritdoc/>
    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter) =>
        Messages.Add(formatter(state, exception));
}
