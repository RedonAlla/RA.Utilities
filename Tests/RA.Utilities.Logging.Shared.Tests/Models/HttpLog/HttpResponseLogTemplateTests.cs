using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Logging.Shared.Models.HttpLog;

namespace RA.Utilities.Logging.Shared.Tests.Models.HttpLog;

/// <summary>
/// Contains coverage tests for <see cref="HttpResponseLogTemplate"/>.
/// </summary>
public class HttpResponseLogTemplateTests
{
    [Fact]
    public void Properties_RoundTripValues()
    {
        // Arrange
        Dictionary<string, string> headers = new() { ["Content-Type"] = "application/json" };
        object body = new();

        // Act
        var template = new HttpResponseLogTemplate
        {
            ResponseHeaders = headers,
            StatusCode = 201,
            ResponseBody = body,
            Duration = "42.7ms",
        };

        // Assert
        template.ResponseHeaders.Should().BeSameAs(headers);
        template.StatusCode.Should().Be(201);
        template.ResponseBody.Should().BeSameAs(body);
        template.Duration.Should().Be("42.7ms");
    }

    [Fact]
    public void NewInstance_HasNullOptionalValues()
    {
        // Act
        var template = new HttpResponseLogTemplate();

        // Assert
        template.ResponseHeaders.Should().BeNull();
        template.StatusCode.Should().BeNull();
        template.ResponseBody.Should().BeNull();
        template.Duration.Should().BeNull();
    }
}
