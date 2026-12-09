using System.Threading.Tasks;
using FluentAssertions;
using RA.Utilities.Integrations.Utilities;

namespace RA.Utilities.Integrations.Tests.Utilities;

/// <summary>
/// Contains unit tests for the <see cref="JsonConverterUtilities"/> class.
/// </summary>
public class JsonConverterUtilitiesTests
{
    private sealed class Sample
    {
        public string Name { get; set; } = string.Empty;

        public string? Optional { get; set; }
    }

    /// <summary>
    /// Verifies that a null object serializes to an empty string.
    /// </summary>
    [Fact]
    public void ToJsonString_WithNullObject_ShouldReturnEmptyString()
    {
        // Act
        string json = JsonConverterUtilities.ToJsonString<string>(null);

        // Assert
        json.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that serialization uses camel-case property names and omits null values.
    /// </summary>
    [Fact]
    public void ToJsonString_WithObject_ShouldUseCamelCaseAndIgnoreNulls()
    {
        // Act
        string json = JsonConverterUtilities.ToJsonString(new Sample { Name = "value" });

        // Assert
        json.Should().Contain("\"name\": \"value\"");
        json.Should().NotContain("optional");
    }

    /// <summary>
    /// Verifies that null, empty and whitespace JSON inputs deserialize to the default value.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToObject_WithMissingJson_ShouldReturnDefault(string? json)
    {
        // Act
        Sample? result = JsonConverterUtilities.ToObject<Sample>(json!);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// Verifies that a JSON string deserializes to the requested type.
    /// </summary>
    [Fact]
    public void ToObject_WithJson_ShouldDeserialize()
    {
        // Act
        Sample? result = JsonConverterUtilities.ToObject<Sample>("""{"name":"value","optional":"x"}""");

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("value");
        result.Optional.Should().Be("x");
    }

    /// <summary>
    /// Verifies that <see cref="JsonConverterUtilities.ToStringContent{TObject}"/> creates UTF-8
    /// JSON content containing the serialized body.
    /// </summary>
    [Fact]
    public async Task ToStringContent_ShouldCreateJsonContent()
    {
        // Arrange
        var sample = new Sample { Name = "value", Optional = "included" };

        // Act
        using var content = JsonConverterUtilities.ToStringContent(sample);

        // Assert
        content.Headers.ContentType.Should().NotBeNull();
        content.Headers.ContentType.MediaType.Should().Be("application/json");
        content.Headers.ContentType.CharSet.Should().Be("utf-8");
        string body = await content.ReadAsStringAsync();
        body.Should().Be(JsonConverterUtilities.ToJsonString(sample));
    }
}
