using System.Collections.Generic;
using System.Net.Mime;
using System.Text.Json.Nodes;
using FluentAssertions;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.Models;
using RA.Utilities.OpenApi.Utilities;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Utilities;

/// <summary>
/// Contains unit tests for the <see cref="OpenApiOperationUtilities"/> class.
/// </summary>
public class OpenApiOperationUtilitiesTests
{
    [Fact]
    public void AddRequestExample_WithMatchingMediaType_ShouldAddExample()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        var example = new OpenApiExample { Summary = "Example" };

        // Act
        OpenApiOperationUtilities.AddRequestExample(operation, "first", example);

        // Assert
        OpenApiMediaType mediaType = operation.RequestBody!.Content![MediaTypeNames.Application.Json];
        mediaType.Examples.Should().ContainKey("first").WhoseValue.Should().BeSameAs(example);
    }

    [Fact]
    public void AddRequestExample_WithoutRequestBody_ShouldDoNothing()
    {
        // Arrange
        var operation = new OpenApiOperation();

        // Act
        OpenApiOperationUtilities.AddRequestExample(operation, "first", new OpenApiExample());

        // Assert
        operation.RequestBody.Should().BeNull();
    }

    [Fact]
    public void AddRequestExample_WithoutMatchingMediaType_ShouldDoNothing()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();

        // Act
        OpenApiOperationUtilities.AddRequestExample(operation, "first", new OpenApiExample(), MediaTypeNames.Text.Plain);

        // Assert
        operation.RequestBody!.Content![MediaTypeNames.Application.Json].Examples.Should().BeNull();
    }

    [Fact]
    public void AddRequestExamples_ShouldAddSerializedExamples()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        OpenApiRequestExample[] examples =
        {
            new OpenApiRequestExample
            {
                ExampleKey = "first",
                Summary = "First example",
                Description = "The first example.",
                Value = new { Name = "Widget", Count = 2 },
            },
            new OpenApiRequestExample
            {
                ExampleKey = "text",
                Value = "plain text",
                MediaType = MediaTypeNames.Text.Plain,
            },
        };

        // Act
        OpenApiOperationUtilities.AddRequestExamples(operation, examples);

        // Assert
        IDictionary<string, IOpenApiExample> requestExamples = operation.RequestBody!.Content![MediaTypeNames.Application.Json].Examples!;
        requestExamples.Should().ContainKey("first");
        requestExamples.Should().NotContainKey("text");

        JsonObject value = requestExamples["first"].Value.Should().BeOfType<JsonObject>().Subject;
        value["name"]!.GetValue<string>().Should().Be("Widget");
        value["count"]!.GetValue<int>().Should().Be(2);
    }

    [Fact]
    public void AddResponseExample_WithMatchingResponse_ShouldAddExample()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        var example = new OpenApiExample { Summary = "Example" };

        // Act
        OpenApiOperationUtilities.AddResponseExample(operation, 200, "success", example);

        // Assert
        operation.Responses!["200"].Content![MediaTypeNames.Application.Json].Examples.Should()
            .ContainKey("success").WhoseValue.Should().BeSameAs(example);
    }

    [Fact]
    public void AddResponseExample_WithoutMatchingResponseOrMediaType_ShouldDoNothing()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();

        // Act
        OpenApiOperationUtilities.AddResponseExample(operation, 404, "missing", new OpenApiExample());
        OpenApiOperationUtilities.AddResponseExample(operation, 200, "text", new OpenApiExample(), MediaTypeNames.Text.Plain);

        // Assert
        operation.Responses!["200"].Content![MediaTypeNames.Application.Json].Examples.Should().BeNull();
    }

    [Fact]
    public void AddResponseExamples_ShouldAddSerializedExamples()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        OpenApiResponseExample[] examples =
        {
            new OpenApiResponseExample
            {
                StatusCode = 200,
                ExampleKey = "success",
                Summary = "Success",
                Value = new { Id = 42 },
            },
        };

        // Act
        OpenApiOperationUtilities.AddResponseExamples(operation, examples);

        // Assert
        IDictionary<string, IOpenApiExample> responseExamples = operation.Responses!["200"].Content![MediaTypeNames.Application.Json].Examples!;
        responseExamples.Should().ContainKey("success");

        JsonObject value = responseExamples["success"].Value.Should().BeOfType<JsonObject>().Subject;
        value["id"]!.GetValue<int>().Should().Be(42);
    }

    [Fact]
    public void AddGeneralErrorResponse_ShouldAddInternalServerErrorExample()
    {
        // Arrange
        OpenApiOperation operation = new();
        operation.Responses!["500"] = new OpenApiResponse
        {
            Content = new Dictionary<string, OpenApiMediaType>
            {
                [MediaTypeNames.Application.Json] = new OpenApiMediaType(),
            },
        };

        // Act
        OpenApiOperationUtilities.AddGeneralErrorResponse(operation);

        // Assert
        IDictionary<string, IOpenApiExample> examples = operation.Responses["500"].Content![MediaTypeNames.Application.Json].Examples!;
        examples.Should().ContainKey("InternalServerError");

        IOpenApiExample example = examples["InternalServerError"];
        example.Summary.Should().Be("Internal server error");
        example.Value.Should().NotBeNull();
    }

    [Fact]
    public void AddRequestExample_WithoutContent_ShouldDoNothing()
    {
        // Arrange
        var operation = new OpenApiOperation { RequestBody = new OpenApiRequestBody() };

        // Act
        OpenApiOperationUtilities.AddRequestExample(operation, "first", new OpenApiExample());

        // Assert
        operation.RequestBody.Content.Should().BeNull();
    }

    [Fact]
    public void AddRequestExample_WhenExamplesAlreadyExist_ShouldAppend()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        OpenApiMediaType mediaType = operation.RequestBody!.Content![MediaTypeNames.Application.Json];
        mediaType.Examples = new Dictionary<string, IOpenApiExample> { ["existing"] = new OpenApiExample() };

        // Act
        OpenApiOperationUtilities.AddRequestExample(operation, "second", new OpenApiExample());

        // Assert
        mediaType.Examples.Should().ContainKeys("existing", "second");
    }

    [Fact]
    public void AddResponseExample_WhenExamplesAlreadyExist_ShouldAppend()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();
        OpenApiMediaType mediaType = operation.Responses!["200"].Content![MediaTypeNames.Application.Json];
        mediaType.Examples = new Dictionary<string, IOpenApiExample> { ["existing"] = new OpenApiExample() };

        // Act
        OpenApiOperationUtilities.AddResponseExample(operation, 200, "second", new OpenApiExample());

        // Assert
        mediaType.Examples.Should().ContainKeys("existing", "second");
    }

    [Fact]
    public void AddRequestExamples_WithEmptyArray_ShouldDoNothing()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();

        // Act
        OpenApiOperationUtilities.AddRequestExamples(operation, []);

        // Assert
        operation.RequestBody!.Content![MediaTypeNames.Application.Json].Examples.Should().BeNull();
    }

    [Fact]
    public void AddResponseExamples_WithEmptyArray_ShouldDoNothing()
    {
        // Arrange
        OpenApiOperation operation = CreateOperation();

        // Act
        OpenApiOperationUtilities.AddResponseExamples(operation, []);

        // Assert
        operation.Responses!["200"].Content![MediaTypeNames.Application.Json].Examples.Should().BeNull();
    }

    private static OpenApiOperation CreateOperation()
    {
        var operation = new OpenApiOperation
        {
            RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    [MediaTypeNames.Application.Json] = new OpenApiMediaType(),
                },
            },
        };

        operation.Responses!["200"] = new OpenApiResponse
        {
            Content = new Dictionary<string, OpenApiMediaType>
            {
                [MediaTypeNames.Application.Json] = new OpenApiMediaType(),
            },
        };

        return operation;
    }
}
