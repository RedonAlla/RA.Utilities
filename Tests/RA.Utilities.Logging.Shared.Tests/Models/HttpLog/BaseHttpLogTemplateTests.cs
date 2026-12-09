using System;
using System.Text.Json;
using FluentAssertions;
using RA.Utilities.Logging.Shared.Models.HttpLog;

namespace RA.Utilities.Logging.Shared.Tests.Models.HttpLog;

/// <summary>
/// Contains coverage tests for <see cref="BaseHttpLogTemplate"/>.
/// </summary>
public class BaseHttpLogTemplateTests
{
    [Fact]
    public void RequestedOn_DefaultsToCurrentUtcTime()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;

        // Act
        var template = new BaseHttpLogTemplate();

        // Assert
        DateTime after = DateTime.UtcNow;
        template.RequestedOn.Kind.Should().Be(DateTimeKind.Utc);
        template.RequestedOn.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }

    [Fact]
    public void NewInstance_HasNullOptionalValues()
    {
        // Act
        var template = new BaseHttpLogTemplate();

        // Assert
        template.Path.Should().BeNull();
        template.RemoteAddress.Should().BeNull();
    }

    [Fact]
    public void ToString_SerializesBaseProperties()
    {
        // Arrange
        var requestedOn = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var template = new BaseHttpLogTemplate
        {
            Path = "/api/orders",
            RequestedOn = requestedOn,
            RemoteAddress = "127.0.0.1",
        };

        // Act
        string serialized = template.ToString();

        // Assert
        using var document = JsonDocument.Parse(serialized);
        document.RootElement.GetProperty(nameof(BaseHttpLogTemplate.Path)).GetString().Should().Be("/api/orders");
        document.RootElement.GetProperty(nameof(BaseHttpLogTemplate.RequestedOn)).GetDateTime().Should().Be(requestedOn);
        document.RootElement.GetProperty(nameof(BaseHttpLogTemplate.RemoteAddress)).GetString().Should().Be("127.0.0.1");
    }

    [Fact]
    public void ToString_CalledThroughDerivedType_SerializesOnlyBaseProperties()
    {
        // Arrange: ToString serializes through the static BaseHttpLogTemplate type, so derived
        // members are not part of the JSON payload.
        var template = new HttpRequestLogTemplate
        {
            Path = "/api/orders",
            Method = "POST",
        };

        // Act
        string serialized = template.ToString();

        // Assert
        serialized.Should().Contain("/api/orders").And.NotContain("Method").And.NotContain("POST");
    }
}
