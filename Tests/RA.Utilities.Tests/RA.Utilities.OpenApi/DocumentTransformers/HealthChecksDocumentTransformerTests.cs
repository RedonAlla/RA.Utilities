using Microsoft.AspNetCore.OpenApi;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using System.Net.Mime;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="HealthChecksDocumentTransformer"/> class.
/// </summary>
public class HealthChecksDocumentTransformerTests
{
    private static OpenApiDocument CreateEmptyDocument() => new();

    [Fact]
    public async Task TransformAsync_ShouldAddHealthCheckPathsSchemasAndTag()
    {
        // Arrange
        var transformer = new HealthChecksDocumentTransformer();
        OpenApiDocument document = CreateEmptyDocument();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Paths.Should().ContainKeys("/health", "/alive");

        OpenApiOperation healthOperation = GetOperation(document, "/health");
        healthOperation.Tags.Should().ContainSingle(tag => tag.Name == "Health");
        healthOperation.Responses.Should().ContainKeys("200", "503");
        healthOperation.Responses["200"].Content.Should().ContainKey(MediaTypeNames.Application.Json);
        healthOperation.Responses["200"].Content![MediaTypeNames.Application.Json].Schema.Should().BeOfType<OpenApiSchemaReference>();

        OpenApiOperation aliveOperation = GetOperation(document, "/alive");
        aliveOperation.Responses!["200"].Content!.Should().ContainKey(MediaTypeNames.Text.Plain);
        OpenApiSchema aliveSchema = aliveOperation.Responses["200"].Content![MediaTypeNames.Text.Plain].Schema
            .Should().BeOfType<OpenApiSchema>().Subject;
        aliveSchema.Type.Should().Be(JsonSchemaType.String);

        document.Components.Should().NotBeNull();
        document.Components.Schemas.Should().ContainKeys("HealthCheckReport", "HealthCheckEntry");

        var reportSchema = (OpenApiSchema)document.Components.Schemas["HealthCheckReport"];
        reportSchema.Type.Should().Be(JsonSchemaType.Object);
        reportSchema.Properties.Should().ContainKeys("status", "totalDuration", "entries");

        var entrySchema = (OpenApiSchema)document.Components.Schemas["HealthCheckEntry"];
        entrySchema.Properties.Should().ContainKeys("data", "description", "duration", "exception", "status", "tags");

        var statusSchema = (OpenApiSchema)reportSchema.Properties["status"];
        statusSchema.Enum.Should().HaveCount(3);

        document.Tags.Should().ContainSingle(tag => tag.Name == "Health");
    }

    [Fact]
    public async Task TransformAsync_CalledTwice_ShouldBeIdempotent()
    {
        // Arrange
        var transformer = new HealthChecksDocumentTransformer();
        OpenApiDocument document = CreateEmptyDocument();
        OpenApiDocumentTransformerContext context = OpenApiTestHelpers.CreateDocumentContext();

        // Act
        await transformer.TransformAsync(document, context, default);
        await transformer.TransformAsync(document, context, default);

        // Assert
        document.Paths.Should().HaveCount(2);
        document.Components!.Schemas.Should().HaveCount(2);
        document.Tags.Should().ContainSingle();
    }

    [Fact]
    public async Task TransformAsync_WithNullPaths_ShouldInitializePaths()
    {
        // Arrange
        var transformer = new HealthChecksDocumentTransformer();
        var document = new OpenApiDocument { Paths = null! };

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Paths.Should().ContainKeys("/health", "/alive");
    }

    [Fact]
    public async Task TransformAsync_WithNullDocument_ShouldThrow()
    {
        // Arrange
        var transformer = new HealthChecksDocumentTransformer();

        // Act
        Func<Task> act = () => transformer.TransformAsync(null!, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task TransformAsync_WithNullContext_ShouldThrow()
    {
        // Arrange
        var transformer = new HealthChecksDocumentTransformer();

        // Act
        Func<Task> act = () => transformer.TransformAsync(CreateEmptyDocument(), null!, default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    private static OpenApiOperation GetOperation(OpenApiDocument document, string path)
    {
        return document.Paths[path].Operations![HttpMethod.Get];
    }
}
