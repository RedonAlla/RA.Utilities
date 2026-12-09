using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="PolymorphismDocumentTransformer"/> class.
/// </summary>
public class PolymorphismDocumentTransformerTests
{
    [Fact]
    public void Constructor_WithNullArguments_ShouldThrow()
    {
        // Act
        Action[] acts =
        [
            () => _ = new PolymorphismDocumentTransformer(null!, new Dictionary<string, Type>()),
            () => _ = new PolymorphismDocumentTransformer("BaseModel", new Dictionary<string, Type>(), null!),
            () => _ = new PolymorphismDocumentTransformer("BaseModel", null!),
        ];

        // Assert
        acts.Should().AllSatisfy(act => act.Should().Throw<ArgumentNullException>());
    }

    [Fact]
    public async Task TransformAsync_WithNullDocument_ShouldDoNothing()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer("BaseModel", new Dictionary<string, Type>());

        // Act
        Func<Task> act = () => transformer.TransformAsync(null!, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task TransformAsync_WithoutComponents_ShouldDoNothing()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer("BaseModel", new Dictionary<string, Type>());
        var document = new OpenApiDocument();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithoutBaseSchema_ShouldDoNothing()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer("BaseModel", new Dictionary<string, Type> { ["DerivedModel"] = typeof(DerivedModel) });
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents { Schemas = new Dictionary<string, IOpenApiSchema>() },
        };

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components.Schemas.Should().BeEmpty();
    }

    [Fact]
    public async Task TransformAsync_WhenBaseSchemaIsAReference_ShouldDoNothing()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer("BaseModel", new Dictionary<string, Type> { ["DerivedModel"] = typeof(DerivedModel) });
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>
                {
                    ["BaseModel"] = new OpenApiSchemaReference("BaseModel"),
                },
            },
        };

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components.Schemas["BaseModel"].Should().BeOfType<OpenApiSchemaReference>();
    }

    [Fact]
    public async Task TransformAsync_WithoutDescriptionGroups_ShouldConfigureDiscriminatorButNotGenerateSchemas()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer(
            "BaseModel",
            new Dictionary<string, Type> { ["DerivedModel"] = typeof(DerivedModel) },
            "kind");

        var baseSchema = new OpenApiSchema { Type = JsonSchemaType.Object };
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema> { ["BaseModel"] = baseSchema },
            },
        };

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components.Schemas.Should().ContainSingle();
        baseSchema.Discriminator.Should().NotBeNull();
        baseSchema.Discriminator.PropertyName.Should().Be("kind");
        baseSchema.Discriminator.Mapping.Should().ContainKey("DerivedModel");
        baseSchema.OneOf.Should().ContainSingle();
    }

    [Fact]
    public async Task TransformAsync_WithParameterDescription_ShouldGenerateMissingDerivedSchemas()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer(
            "BaseModel",
            new Dictionary<string, Type> { ["DerivedModel"] = typeof(DerivedModel) });

        var baseSchema = new OpenApiSchema { Type = JsonSchemaType.Object };
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema> { ["BaseModel"] = baseSchema },
            },
        };

        var description = new ApiDescription();
        description.ParameterDescriptions.Add(new ApiParameterDescription { Name = "body", Type = typeof(DerivedModel) });
        IReadOnlyList<ApiDescriptionGroup> groups = [new ApiDescriptionGroup("v1", [description])];

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, groups), default);

        // Assert
        document.Components.Schemas.Should().ContainKey("DerivedModel");
        baseSchema.Discriminator!.PropertyName.Should().Be("Type");
        baseSchema.OneOf.Should().ContainSingle();
        OpenApiSchemaReference oneOfReference = baseSchema.OneOf[0].Should().BeOfType<OpenApiSchemaReference>().Subject;
        oneOfReference.Reference.Id.Should().Be("DerivedModel");
    }

    [Fact]
    public async Task TransformAsync_WhenDerivedSchemaAlreadyExists_ShouldNotReplaceIt()
    {
        // Arrange
        var transformer = new PolymorphismDocumentTransformer(
            "BaseModel",
            new Dictionary<string, Type> { ["DerivedModel"] = typeof(DerivedModel) });

        var existingDerivedSchema = new OpenApiSchema { Type = JsonSchemaType.Object, Description = "Existing schema." };
        var baseSchema = new OpenApiSchema { Type = JsonSchemaType.Object };
        var document = new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>
                {
                    ["BaseModel"] = baseSchema,
                    ["DerivedModel"] = existingDerivedSchema,
                },
            },
        };

        var description = new ApiDescription();
        description.ParameterDescriptions.Add(new ApiParameterDescription { Name = "body", Type = typeof(DerivedModel) });
        IReadOnlyList<ApiDescriptionGroup> groups = [new ApiDescriptionGroup("v1", [description])];

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, groups), default);

        // Assert
        document.Components.Schemas["DerivedModel"].Should().BeSameAs(existingDerivedSchema);
        baseSchema.Discriminator.Should().NotBeNull();
    }

    public class BaseModel
    {
        public string? Name { get; set; }
    }

    public sealed class DerivedModel : BaseModel
    {
        public string? Extra { get; set; }
    }
}
