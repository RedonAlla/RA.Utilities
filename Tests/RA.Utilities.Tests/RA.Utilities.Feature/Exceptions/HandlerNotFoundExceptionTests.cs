using System;
using FluentAssertions;
using RA.Utilities.Feature.Exceptions;
using Xunit;

namespace RA.Utilities.Tests.RA.Utilities.Feature.Exceptions;

/// <summary>
/// Contains tests for <see cref="HandlerNotFoundException"/>.
/// </summary>
public class HandlerNotFoundExceptionTests
{
    /// <summary>
    /// Verifies that the exception exposes the message type and builds the guidance message.
    /// </summary>
    [Fact]
    public void Constructor_ShouldExposeMessageTypeAndGuidance()
    {
        // Arrange
        Type messageType = typeof(HandlerNotFoundMessage);

        // Act
        var exception = new HandlerNotFoundException(messageType);

        // Assert
        exception.MessageType.Should().Be(messageType);
        exception.Message.Should()
            .Contain(nameof(HandlerNotFoundMessage))
            .And.Contain("IRequest<TResponse>")
            .And.Contain("IRequest")
            .And.Contain("INotification");
    }

    /// <summary>
    /// Verifies that a supplied reason is appended to the guidance message.
    /// </summary>
    [Fact]
    public void Constructor_WithReason_ShouldAppendReason()
    {
        // Arrange
        const string reason = "Add a matching handler registration.";

        // Act
        var exception = new HandlerNotFoundException(typeof(HandlerNotFoundMessage), reason);

        // Assert
        exception.Message.Should().EndWith(reason);
        exception.MessageType.Should().Be(typeof(HandlerNotFoundMessage));
    }

    /// <summary>
    /// Verifies that a null message type is rejected.
    /// </summary>
    [Fact]
    public void Constructor_WithNullMessageType_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => _ = new HandlerNotFoundException(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithParameterName("messageType");
    }
}

/// <summary>
/// A message type used by the handler not found exception tests.
/// </summary>
public sealed record HandlerNotFoundMessage;
