using Microsoft.AspNetCore.OpenApi;
using System;
using System.Net.Mime;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.OperationTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.OperationTransformers;

/// <summary>
/// Contains unit tests for the <see cref="DefaultResponsesOperationTransformer"/> class.
/// </summary>
public class DefaultResponsesOperationTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithoutErrorResponse_ShouldAddInternalServerErrorResponse()
    {
        // Arrange
        var transformer = new DefaultResponsesOperationTransformer();
        var operation = new OpenApiOperation();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        OpenApiOperationTransformerContext context = OpenApiTestHelpers.CreateOperationContext(provider);

        // Act
        await transformer.TransformAsync(operation, context, default);

        // Assert
        operation.Responses.Should().ContainKey("500");

        var response = (OpenApiResponse)operation.Responses["500"];
        response.Description.Should().NotBeNullOrWhiteSpace();
        response.Content.Should().ContainKey(MediaTypeNames.Application.Json);

        OpenApiMediaType mediaType = response.Content[MediaTypeNames.Application.Json];
        mediaType.Schema.Should().NotBeNull();
        mediaType.Examples.Should().ContainKey("500");
        mediaType.Examples["500"].Summary.Should().Be("Default error response");
        mediaType.Examples["500"].Value.Should().NotBeNull();
    }

    [Fact]
    public async Task TransformAsync_WithExistingErrorResponse_ShouldKeepIt()
    {
        // Arrange
        var transformer = new DefaultResponsesOperationTransformer();
        var operation = new OpenApiOperation { Responses = new OpenApiResponses() };
        var existingResponse = new OpenApiResponse { Description = "Existing." };
        operation.Responses["500"] = existingResponse;

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        OpenApiOperationTransformerContext context = OpenApiTestHelpers.CreateOperationContext(provider);

        // Act
        await transformer.TransformAsync(operation, context, default);

        // Assert
        operation.Responses["500"].Should().BeSameAs(existingResponse);
        existingResponse.Content.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithNullResponses_ShouldCreateResponsesCollection()
    {
        // Arrange
        var transformer = new DefaultResponsesOperationTransformer();
        var operation = new OpenApiOperation { Responses = null };

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        OpenApiOperationTransformerContext context = OpenApiTestHelpers.CreateOperationContext(provider);

        // Act
        await transformer.TransformAsync(operation, context, default);

        // Assert
        operation.Responses.Should().NotBeNull();
        operation.Responses.Should().ContainKey("500");
    }

    [Fact]
    public async Task TransformAsync_WithNullOperation_ShouldThrow()
    {
        // Arrange
        var transformer = new DefaultResponsesOperationTransformer();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        OpenApiOperationTransformerContext context = OpenApiTestHelpers.CreateOperationContext(provider);

        // Act
        Func<Task> act = () => transformer.TransformAsync(null!, context, default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task TransformAsync_WithNullContext_ShouldThrow()
    {
        // Arrange
        var transformer = new DefaultResponsesOperationTransformer();

        // Act
        Func<Task> act = () => transformer.TransformAsync(new OpenApiOperation(), null!, default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}
