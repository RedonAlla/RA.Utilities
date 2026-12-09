using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RA.Utilities.Core.Results;
using RA.Utilities.Dispatcher.Abstractions;
using RA.Utilities.Dispatcher.Behaviors;
using RA.Utilities.Dispatcher.Extensions;
using RA.Utilities.Dispatcher.Models;

namespace RA.Utilities.Dispatcher.Tests;

/// <summary>
/// Verifies the built-in notification behaviors: retry (happy path, recovery, give-up),
/// logging, and metrics — each wraps a single handler and passes its result through.
/// </summary>
public class NotificationBehaviorsTests
{
    [Fact]
    public async Task RetryBehavior_SuccessfulHandler_RunsOnce()
    {
        using ServiceProvider provider = CreateRetryProvider<RetryNotification>();
        IDispatcher dispatcher = provider.GetRequiredService<IDispatcher>();

        FlakyNotificationHandler.Attempts = 0;
        FlakyNotificationHandler.FailuresBeforeSuccess = 0;
        Result result = await dispatcher.Publish(new RetryNotification());

        result.IsSuccess.Should().BeTrue();
        FlakyNotificationHandler.Attempts.Should().Be(1);
    }

    [Fact]
    public async Task RetryBehavior_FailingThenSucceedingHandler_RetriesAndRecovers()
    {
        using ServiceProvider provider = CreateRetryProvider<RetryNotification>();
        IDispatcher dispatcher = provider.GetRequiredService<IDispatcher>();

        FlakyNotificationHandler.Attempts = 0;
        FlakyNotificationHandler.FailuresBeforeSuccess = 1;

        Result result = await dispatcher.Publish(new RetryNotification());

        result.IsSuccess.Should().BeTrue();
        FlakyNotificationHandler.Attempts.Should().Be(2);
    }

    [Fact]
    public async Task RetryBehavior_AlwaysFailingHandler_ReturnsLastFailure_AfterMaxRetries()
    {
        using ServiceProvider provider = CreateRetryProvider<GiveUpNotification>();
        IDispatcher dispatcher = provider.GetRequiredService<IDispatcher>();

        GiveUpNotificationHandler.Attempts = 0;
        Result result = await dispatcher.Publish(new GiveUpNotification());

        result.IsFailure.Should().BeTrue();
        result.Exception.Should().BeOfType<InvalidOperationException>();
        GiveUpNotificationHandler.Attempts.Should().Be(3); // maxRetries default
    }

    [Fact]
    public async Task LoggingAndMetricsBehaviors_PassTheResultThrough()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDispatcher();
        services.AddTransient<INotificationBehavior<MeasuredNotification>, NotificationLoggingBehavior<MeasuredNotification>>();
        services.AddTransient<INotificationBehavior<MeasuredNotification>, NotificationMetricsBehavior<MeasuredNotification>>();
        using ServiceProvider provider = services.BuildServiceProvider();
        IDispatcher dispatcher = provider.GetRequiredService<IDispatcher>();

        Result result = await dispatcher.Publish(new MeasuredNotification("order-1"));

        result.IsSuccess.Should().BeTrue();
        MeasuredNotificationHandler.ReceivedPayloads.Should().Contain("order-1");
    }

    [Fact]
    public void NotificationLoggingBehavior_Constructor_WithNullLogger_Throws()
    {
        Action act = () => _ = new NotificationLoggingBehavior<RetryNotification>(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task NotificationLoggingBehavior_ContextOverload_OnFailure_LogsWarning()
    {
        var logger = new ListLogger<NotificationLoggingBehavior<MeasuredNotification>>();
        var behavior = new NotificationLoggingBehavior<MeasuredNotification>(logger);
        var context = new PipelineContext<NotificationTestContext>();

        Result result = await behavior.HandleAsync<NotificationTestContext>(
            new MeasuredNotification("order-2"),
            _ => ValueTask.FromResult(Result.Failure(new InvalidOperationException("boom"))),
            context,
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        logger.Entries.Should().Contain(entry =>
            entry.Level == LogLevel.Warning
            && entry.Message.Contains("[Notification Logging] Failed.", StringComparison.Ordinal));
    }

    [Fact]
    public void NotificationMetricsBehavior_Constructor_WithNullLogger_Throws()
    {
        Action act = () => _ = new NotificationMetricsBehavior<RetryNotification>(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task NotificationMetricsBehavior_ContextOverload_LogsWarningForSlowHandler()
    {
        var logger = new ListLogger<NotificationMetricsBehavior<MeasuredNotification>>();
        var behavior = new NotificationMetricsBehavior<MeasuredNotification>(logger);
        var context = new PipelineContext<NotificationTestContext>();

        Result result = await behavior.HandleAsync<NotificationTestContext>(
            new MeasuredNotification("slow"),
            _ => SlowNext(),
            context,
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        logger.Entries.Should().Contain(entry =>
            entry.Level == LogLevel.Warning
            && entry.Message.Contains("Long running notification", StringComparison.Ordinal));

        static async ValueTask<Result> SlowNext()
        {
            await Task.Delay(550);
            return Result.Success();
        }
    }

    [Fact]
    public void NotificationRetryBehavior_Constructor_RejectsInvalidArguments()
    {
        Action nullLogger = () => _ = new NotificationRetryBehavior<RetryNotification>(null!);
        Action zeroRetries = () => _ = new NotificationRetryBehavior<RetryNotification>(
            new ListLogger<NotificationRetryBehavior<RetryNotification>>(), maxRetries: 0);
        Action negativeDelay = () => _ = new NotificationRetryBehavior<RetryNotification>(
            new ListLogger<NotificationRetryBehavior<RetryNotification>>(), baseDelayMilliseconds: -1);

        nullLogger.Should().Throw<ArgumentNullException>();
        zeroRetries.Should().Throw<ArgumentOutOfRangeException>();
        negativeDelay.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task NotificationRetryBehavior_ContextOverload_RunsTheNextDelegate()
    {
        var behavior = new NotificationRetryBehavior<RetryNotification>(
            new ListLogger<NotificationRetryBehavior<RetryNotification>>(), maxRetries: 2, baseDelayMilliseconds: 0);
        var context = new PipelineContext<NotificationTestContext>();

        Result result = await behavior.HandleAsync<NotificationTestContext>(
            new RetryNotification(),
            received => ValueTask.FromResult(received == context ? Result.Success() : Result.Failure(new InvalidOperationException("wrong context"))),
            context,
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task NotificationRetryBehavior_WhenNextThrows_ReturnsCaughtFailure()
    {
        var logger = new ListLogger<NotificationRetryBehavior<RetryNotification>>();
        var behavior = new NotificationRetryBehavior<RetryNotification>(logger, maxRetries: 1, baseDelayMilliseconds: 0);

        Result result = await behavior.HandleAsync(
            new RetryNotification(),
            static () => throw new InvalidOperationException("thrown failure"),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Exception.Should().BeOfType<InvalidOperationException>();
        logger.Entries.Should().Contain(entry =>
            entry.Level == LogLevel.Error
            && entry.Message.Contains("All 1 attempts failed", StringComparison.Ordinal));
    }

    private static ServiceProvider CreateRetryProvider<TNotification>()
        where TNotification : INotification
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDispatcher();
        // Zero backoff so the tests measure the retry machinery, not a delay loop.
        services.AddTransient<INotificationBehavior<TNotification>>(sp =>
            new NotificationRetryBehavior<TNotification>(
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<NotificationRetryBehavior<TNotification>>>(),
                maxRetries: 3,
                baseDelayMilliseconds: 0));
        return services.BuildServiceProvider();
    }
}

public class NotificationTestContext
{
    public string? CorrelationId { get; set; }
}

public record RetryNotification : INotification;

public class FlakyNotificationHandler : INotificationHandler<RetryNotification>
{
    public static int Attempts { get; set; }
    public static int FailuresBeforeSuccess { get; set; }

    public ValueTask<Result> HandleAsync(RetryNotification notification, CancellationToken cancellationToken)
    {
        Attempts++;
        if (Attempts <= FailuresBeforeSuccess)
            return ValueTask.FromResult(Result.Failure(new InvalidOperationException("transient failure")));

        return ValueTask.FromResult(Result.Success());
    }
}

public record GiveUpNotification : INotification;

public class GiveUpNotificationHandler : INotificationHandler<GiveUpNotification>
{
    public static int Attempts { get; set; }

    public ValueTask<Result> HandleAsync(GiveUpNotification notification, CancellationToken cancellationToken)
    {
        Attempts++;
        return ValueTask.FromResult(Result.Failure(new InvalidOperationException("permanent failure")));
    }
}

public record MeasuredNotification(string Payload) : INotification;

public class MeasuredNotificationHandler : INotificationHandler<MeasuredNotification>
{
    public static System.Collections.Generic.List<string> ReceivedPayloads { get; } = [];

    public ValueTask<Result> HandleAsync(MeasuredNotification notification, CancellationToken cancellationToken)
    {
        ReceivedPayloads.Add(notification.Payload);
        return ValueTask.FromResult(Result.Success());
    }
}
