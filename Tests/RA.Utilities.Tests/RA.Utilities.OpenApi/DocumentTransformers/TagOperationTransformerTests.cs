using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="TagOperationTransformer"/> class.
/// </summary>
public class TagOperationTransformerTests
{
    [Fact]
    public void Constructor_WithNullTags_ShouldThrow()
    {
        // Act
        Action act = () => _ = new TagOperationTransformer(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task TransformAsync_WithEmptyTags_ShouldNotAddTags()
    {
        // Arrange
        var transformer = new TagOperationTransformer(new Dictionary<string, string>());
        var document = new OpenApiDocument();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithoutExistingTags_ShouldAddAllConfiguredTags()
    {
        // Arrange
        var tags = new Dictionary<string, string>
        {
            ["Orders"] = "Order operations.",
            ["Payments"] = "Payment operations.",
        };

        var transformer = new TagOperationTransformer(tags);
        var document = new OpenApiDocument();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Tags.Should().NotBeNull();
        document.Tags.Should().HaveCount(2);
        document.Tags.Should().Contain(tag => tag.Name == "Orders" && tag.Description == "Order operations.");
        document.Tags.Should().Contain(tag => tag.Name == "Payments" && tag.Description == "Payment operations.");
    }

    [Fact]
    public async Task TransformAsync_WithExistingTags_ShouldUpdateDescriptionsAndAddMissingTags()
    {
        // Arrange
        var document = new OpenApiDocument
        {
            Tags = new HashSet<OpenApiTag>
            {
                new() { Name = "Orders", Description = "Old description." },
                new() { Name = "Unrelated", Description = "Keep me." },
            },
        };

        var transformer = new TagOperationTransformer(new Dictionary<string, string>
        {
            ["Orders"] = "New description.",
            ["Payments"] = "Payment operations.",
        });

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Tags.Should().HaveCount(3);
        document.Tags.Should().Contain(tag => tag.Name == "Orders" && tag.Description == "New description.");
        document.Tags.Should().Contain(tag => tag.Name == "Unrelated" && tag.Description == "Keep me.");
        document.Tags.Should().Contain(tag => tag.Name == "Payments" && tag.Description == "Payment operations.");
    }

    [Fact]
    public async Task TransformAsync_WithExistingTagWithoutName_ShouldIgnoreItAndAddConfiguredTag()
    {
        // Arrange
        var document = new OpenApiDocument
        {
            Tags = new HashSet<OpenApiTag> { new() { Description = "Nameless tag." } },
        };

        var transformer = new TagOperationTransformer(new Dictionary<string, string> { ["Orders"] = "Order operations." });

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Tags.Should().HaveCount(2);
        document.Tags.Should().Contain(tag => tag.Name == "Orders" && tag.Description == "Order operations.");
    }
}
