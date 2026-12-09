using FluentAssertions;
using RA.Utilities.Logging.Shared.Exceptions;

namespace RA.Utilities.Logging.Shared.Tests.Exceptions;

/// <summary>
/// Contains coverage tests for <see cref="LoggerDisabledException"/> and
/// <see cref="LoggerDisabledException{T}"/>.
/// </summary>
public class LoggerDisabledExceptionTests
{
    private const string DefaultMessage = "Logging is not enabled. Loggers will not write any messages.";

    [Fact]
    public void Constructor_WithoutMessage_UsesDefaultMessage()
    {
        // Act
        string message = new LoggerDisabledException().Message;

        // Assert
        message.Should().Be(DefaultMessage);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankMessage_UsesDefaultMessage(string message)
    {
        // Act
        string actual = new LoggerDisabledException(message).Message;

        // Assert
        actual.Should().Be(DefaultMessage);
    }

    [Fact]
    public void Constructor_WithMessage_PreservesMessage()
    {
        // Act
        string message = new LoggerDisabledException("custom failure").Message;

        // Assert
        message.Should().Be("custom failure");
    }

    [Fact]
    public void GenericConstructor_EmbedsLoggerTypeName()
    {
        // Act
        string message = new LoggerDisabledException<string>().Message;

        // Assert
        message.Should().Be(
            $"The logger of type '{typeof(string)}' is disabled. Enable logging, or remove the registration for this logger type.");
    }

    [Fact]
    public void GenericException_DerivesFromNonGenericException()
    {
        // Assert
        new LoggerDisabledException<string>().Should().BeAssignableTo<LoggerDisabledException>();
    }
}
