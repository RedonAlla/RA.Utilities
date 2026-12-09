using System;
using FluentAssertions;
using RA.Utilities.Dispatcher.Exceptions;

namespace RA.Utilities.Dispatcher.Tests;

/// <summary>
/// Verifies the diagnostic messages produced by <see cref="HandlerNotFoundException"/>, with and
/// without an explicit reason.
/// </summary>
public class HandlerNotFoundExceptionTests
{
    [Fact]
    public void MessageTypeConstructor_BuildsMessageWithoutReason()
    {
        var exception = new HandlerNotFoundException(typeof(string));

        exception.MessageType.Should().Be<string>();
        exception.Message.Should().Contain("Handler for message of type 'String' was not found.");
    }

    [Fact]
    public void ReasonConstructor_AppendsReasonAndSetsMessageType()
    {
        var exception = new HandlerNotFoundException(typeof(string), "Register the handler first.");

        exception.MessageType.Should().Be<string>();
        exception.Message.Should().Contain("was not found.").And.Contain("Register the handler first.");
    }
}
