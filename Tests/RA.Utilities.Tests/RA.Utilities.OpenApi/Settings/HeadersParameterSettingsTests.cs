using FluentAssertions;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.Settings;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Settings;

/// <summary>
/// Contains unit tests for the <see cref="HeadersParameterSettings"/> and <see cref="HeaderDefinition"/> classes.
/// </summary>
public class HeadersParameterSettingsTests
{
    [Fact]
    public void HeadersParameterSettings_ShouldExposeDefaults()
    {
        // Arrange
        var settings = new HeadersParameterSettings();

        // Act & Assert
        HeadersParameterSettings.AppSettingsKey.Should().Be("OpenApiHeaders");

        settings.RequestHeaders.Should().ContainSingle();
        settings.RequestHeaders[0].Name.Should().Be("x-request-id");
        settings.RequestHeaders[0].Required.Should().BeTrue();
        settings.RequestHeaders[0].Type.Should().Be(JsonSchemaType.String);
        settings.RequestHeaders[0].Format.Should().Be("uuid");
        settings.RequestHeaders[0].Value.Should().NotBeNull();

        settings.ResponseHeaders.Should().HaveCount(2);
        settings.ResponseHeaders[0].Name.Should().Be("x-request-id");
        settings.ResponseHeaders[1].Name.Should().Be("trace-id");
    }

    [Fact]
    public void HeaderDefinition_ShouldProvideDefaultsAndRoundTripValues()
    {
        // Arrange
        var header = new HeaderDefinition();

        // Act & Assert
        header.Name.Should().BeEmpty();
        header.Description.Should().BeEmpty();
        header.Required.Should().BeTrue();
        header.Type.Should().Be(JsonSchemaType.String);
        header.Format.Should().BeNull();
        header.Value.Should().BeNull();

        header.Name = "x-correlation-id";
        header.Description = "Correlation identifier.";
        header.Required = false;
        header.Type = JsonSchemaType.Integer;
        header.Format = "int64";
        header.Value = 42;

        header.Name.Should().Be("x-correlation-id");
        header.Description.Should().Be("Correlation identifier.");
        header.Required.Should().BeFalse();
        header.Type.Should().Be(JsonSchemaType.Integer);
        header.Format.Should().Be("int64");
        header.Value.Should().Be(42);
    }
}
