using FluentAssertions;
using RA.Utilities.Logging.Shared.Constants;

namespace RA.Utilities.Logging.Shared.Tests.Constants;

/// <summary>
/// Contains coverage tests for <see cref="LoggingConstants"/>.
/// </summary>
public class LoggingConstantsTests
{
    [Fact]
    public void XRequestId_HasCorrelationHeaderValue()
    {
        // Assert
        LoggingConstants.XRequestId.Should().Be("x-request-id");
    }

    [Fact]
    public void TraceId_HasTraceIdentifierValue()
    {
        // Assert
        LoggingConstants.TraceId.Should().Be("TraceId");
    }
}
