using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using RA.Utilities.Feature.Abstractions;
using RA.Utilities.Feature.Handlers;
using RA.Utilities.Feature.Models;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Handlers;

/// <summary>
/// Contains tests for the <see cref="RequestHandler{TRequest, TResponse}"/> and
/// <see cref="RequestHandler{TRequest}"/> base classes.
/// </summary>
public class RequestHandlerTests
{
    /// <summary>
    /// Verifies that the response base class forwards calls without a context to the abstract handler.
    /// </summary>
    [Fact]
    public async Task ResponseHandler_ShouldDelegateNonContextCall()
    {
        // Arrange
        IRequestHandler<BaseResponseRequest, string> handler = new BaseResponseHandler();

        // Act
        string result = await handler.HandleAsync(new BaseResponseRequest("a"), CancellationToken.None);

        // Assert
        result.Should().Be("handled:a");
    }

    /// <summary>
    /// Verifies that the response base class forwards context-aware calls to the default
    /// context implementation, which delegates to the abstract handler.
    /// </summary>
    [Fact]
    public async Task ResponseHandler_ShouldDelegateContextCall()
    {
        // Arrange
        IRequestHandler<BaseResponseRequest, string> handler = new BaseResponseHandler();

        // Act
        string result = await handler.HandleAsync(
            new BaseResponseRequest("b"),
            new PipelineContext<BaseHandlerContext>(),
            CancellationToken.None);

        // Assert
        result.Should().Be("handled:b");
    }

    /// <summary>
    /// Verifies that the void base class forwards calls without a context to the abstract handler.
    /// </summary>
    [Fact]
    public async Task VoidHandler_ShouldDelegateNonContextCall()
    {
        // Arrange
        var handler = new BaseVoidHandler();
        IRequestHandler<BaseVoidRequest> requestHandler = handler;

        // Act
        await requestHandler.HandleAsync(new BaseVoidRequest("c"), CancellationToken.None);

        // Assert
        handler.HandledRequests.Should().ContainSingle().Which.Should().Be("c");
    }

    /// <summary>
    /// Verifies that the void base class forwards context-aware calls to the default
    /// context implementation, which delegates to the abstract handler.
    /// </summary>
    [Fact]
    public async Task VoidHandler_ShouldDelegateContextCall()
    {
        // Arrange
        var handler = new BaseVoidHandler();
        IRequestHandler<BaseVoidRequest> requestHandler = handler;

        // Act
        await requestHandler.HandleAsync(
            new BaseVoidRequest("d"),
            new PipelineContext<BaseHandlerContext>(),
            CancellationToken.None);

        // Assert
        handler.HandledRequests.Should().ContainSingle().Which.Should().Be("d");
    }
}

/// <summary>
/// A request with a response used by the request handler base class tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record BaseResponseRequest(string Value) : IRequest<string>;

/// <summary>
/// A request without a response used by the request handler base class tests.
/// </summary>
/// <param name="Value">The request payload.</param>
public sealed record BaseVoidRequest(string Value) : IRequest;

/// <summary>
/// A pipeline context type used by the request handler base class tests.
/// </summary>
public sealed class BaseHandlerContext
{
    /// <summary>
    /// Gets or sets the correlation identifier.
    /// </summary>
    public string? CorrelationId { get; set; }
}

/// <summary>
/// A handler deriving from <see cref="RequestHandler{TRequest, TResponse}"/>.
/// </summary>
public sealed class BaseResponseHandler : RequestHandler<BaseResponseRequest, string>
{
    /// <inheritdoc/>
    public override Task<string> HandleAsync(BaseResponseRequest request, CancellationToken cancellationToken) =>
        Task.FromResult($"handled:{request.Value}");
}

/// <summary>
/// A handler deriving from <see cref="RequestHandler{TRequest}"/>.
/// </summary>
public sealed class BaseVoidHandler : RequestHandler<BaseVoidRequest>
{
    /// <summary>
    /// Gets the payloads handled through the abstract method.
    /// </summary>
    public List<string> HandledRequests { get; } = [];

    /// <inheritdoc/>
    public override Task HandleAsync(BaseVoidRequest request, CancellationToken cancellationToken)
    {
        HandledRequests.Add(request.Value);
        return Task.CompletedTask;
    }
}
