using System.Net.Mime;
using FluentAssertions;
using RA.Utilities.OpenApi.Models;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Models;

/// <summary>
/// Contains unit tests for the OpenAPI example model classes.
/// </summary>
public class OpenApiExampleModelTests
{
    [Fact]
    public void OpenApiExampleModel_ShouldProvideDefaultsAndRoundTripValues()
    {
        // Arrange
        var model = new OpenApiExampleModel();

        // Act & Assert
        model.ExampleKey.Should().BeEmpty();
        model.Summary.Should().BeEmpty();
        model.Description.Should().BeEmpty();
        model.Value.Should().Be(string.Empty);
        model.MediaType.Should().Be(MediaTypeNames.Application.Json);

        model.ExampleKey = "example";
        model.Summary = "Summary";
        model.Description = "Description";
        model.Value = 42;
        model.MediaType = MediaTypeNames.Text.Plain;

        model.ExampleKey.Should().Be("example");
        model.Summary.Should().Be("Summary");
        model.Description.Should().Be("Description");
        model.Value.Should().Be(42);
        model.MediaType.Should().Be(MediaTypeNames.Text.Plain);
    }

    [Fact]
    public void OpenApiRequestExample_ShouldDeriveFromExampleModel()
    {
        // Arrange & Act
        var example = new OpenApiRequestExample { ExampleKey = "request" };

        // Assert
        example.Should().BeAssignableTo<OpenApiExampleModel>();
        example.ExampleKey.Should().Be("request");
    }

    [Fact]
    public void OpenApiResponseExample_ShouldExposeStatusCode()
    {
        // Arrange
        var example = new OpenApiResponseExample();

        // Act & Assert
        example.StatusCode.Should().Be(0);
        example.Should().BeAssignableTo<OpenApiExampleModel>();

        example.StatusCode = 201;
        example.StatusCode.Should().Be(201);
    }
}
