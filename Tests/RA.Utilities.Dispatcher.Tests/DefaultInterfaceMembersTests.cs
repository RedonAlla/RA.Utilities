using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using RA.Utilities.Core.Results;
using RA.Utilities.Dispatcher.Abstractions;
using RA.Utilities.Dispatcher.Models;

namespace RA.Utilities.Dispatcher.Tests;

/// <summary>
/// Verifies the default context-aware overloads declared on the dispatcher interfaces: an
/// implementation that only provides the plain method still participates in a context-aware
/// pipeline, because the interface forwards the call to the plain method.
/// </summary>
public class DefaultInterfaceMembersTests
{
    [Fact]
    public async Task RequestHandler_VoidContextOverload_ForwardsToPlainMethod()
    {
        var implementation = new PlainVoidHandler();
        IRequestHandler<PlainVoidRequest> handler = implementation;

        Result result = await handler.HandleAsync(
            new PlainVoidRequest(),
            new PipelineContext<PipelineTestContext>(),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        implementation.ReceivedCount.Should().Be(1);
    }

    [Fact]
    public async Task PipelineBehavior_ContextOverload_InvokesContextAwareNext()
    {
        IPipelineBehavior<ClosedBehaviorRequest, string> behavior = new ClosedNoOpBehavior();
        var context = new PipelineContext<PipelineTestContext>();

        Result<string> result = await behavior.HandleAsync<PipelineTestContext>(
            new ClosedBehaviorRequest(),
            received => ValueTask.FromResult(Result.Success(received == context ? "ok" : "wrong")),
            context,
            CancellationToken.None);

        result.Value.Should().Be("ok");
    }

    [Fact]
    public async Task PipelineBehavior_VoidContextOverload_InvokesContextAwareNext()
    {
        IPipelineBehavior<PlainVoidRequest> behavior = new PlainVoidBehavior();
        var context = new PipelineContext<PipelineTestContext>();

        Result result = await behavior.HandleAsync<PipelineTestContext>(
            new PlainVoidRequest(),
            received => ValueTask.FromResult(received == context ? Result.Success() : Result.Failure(new System.InvalidOperationException("wrong context"))),
            context,
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task NotificationBehavior_ContextOverload_InvokesContextAwareNext()
    {
        INotificationBehavior<FanOutNotification> behavior = new FanOutNoOpBehavior();
        var context = new PipelineContext<PipelineTestContext>();

        Result result = await behavior.HandleAsync<PipelineTestContext>(
            new FanOutNotification(1),
            received => ValueTask.FromResult(received == context ? Result.Success() : Result.Failure(new System.InvalidOperationException("wrong context"))),
            context,
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task NotificationHandler_ContextOverload_ForwardsToPlainMethod()
    {
        INotificationHandler<FanOutNotification> handler = new FanOutHandlerA();

        Result result = await handler.HandleAsync(
            new FanOutNotification(99),
            new PipelineContext<PipelineTestContext>(),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        FanOutHandlerA.ReceivedOrderIds.Should().Contain(99);
    }
}

public record PlainVoidRequest : IRequest;

public class PlainVoidHandler : IRequestHandler<PlainVoidRequest>
{
    public int ReceivedCount { get; private set; }

    public ValueTask<Result> HandleAsync(PlainVoidRequest request, CancellationToken cancellationToken)
    {
        ReceivedCount++;
        return ValueTask.FromResult(Result.Success());
    }
}

public class PlainVoidBehavior : IPipelineBehavior<PlainVoidRequest>
{
    public ValueTask<Result> HandleAsync(
        PlainVoidRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken) => next();
}
