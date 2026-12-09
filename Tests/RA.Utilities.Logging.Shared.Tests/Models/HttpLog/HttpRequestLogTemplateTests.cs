using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Logging.Shared.Models.HttpLog;

namespace RA.Utilities.Logging.Shared.Tests.Models.HttpLog;

/// <summary>
/// Contains coverage tests for <see cref="HttpRequestLogTemplate"/>.
/// </summary>
public class HttpRequestLogTemplateTests
{
    [Fact]
    public void Properties_RoundTripValues()
    {
        // Arrange
        Dictionary<string, string> headers = new() { ["Accept"] = "application/json" };
        object body = new();

        // Act
        var template = new HttpRequestLogTemplate
        {
            Scheme = "https",
            Method = "POST",
            Host = "example.com",
            QueryString = "?page=2",
            RequestHeaders = headers,
            RequestBody = body,
        };

        // Assert
        template.Scheme.Should().Be("https");
        template.Method.Should().Be("POST");
        template.Host.Should().Be("example.com");
        template.QueryString.Should().Be("?page=2");
        template.RequestHeaders.Should().BeSameAs(headers);
        template.RequestBody.Should().BeSameAs(body);
    }

    [Fact]
    public void NewInstance_HasNullOptionalValues()
    {
        // Act
        var template = new HttpRequestLogTemplate();

        // Assert
        template.Scheme.Should().BeNull();
        template.Method.Should().BeNull();
        template.Host.Should().BeNull();
        template.QueryString.Should().BeNull();
        template.RequestHeaders.Should().BeNull();
        template.RequestBody.Should().BeNull();
    }
}
