using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.Models;
using RA.Utilities.OpenApi.OperationTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.OperationTransformers;

/// <summary>
/// Contains unit tests for the <see cref="GroupTagsDocumentTransformer"/> class.
/// </summary>
public class GroupTagsDocumentTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithNullDocument_ShouldThrow()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        Func<Task> act = () => transformer.TransformAsync(null!, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task TransformAsync_WithNullContext_ShouldThrow()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();

        // Act
        Func<Task> act = () => transformer.TransformAsync(new OpenApiDocument(), null!, default);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task TransformAsync_WithoutDescriptionGroups_ShouldDoNothing()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithSummaryAndDescription_ShouldComposeTagDescription()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Summary: "Orders", Description: "Order operations."),
            new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().ContainSingle(tag => tag.Name == "Orders" && tag.Description == "**Orders**\n\nOrder operations.");
    }

    [Fact]
    public async Task TransformAsync_WithSummaryOnly_ShouldUseSummaryAsDescription()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Summary: "Orders"),
            new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().ContainSingle(tag => tag.Name == "Orders" && tag.Description == "Orders");
    }

    [Fact]
    public async Task TransformAsync_WithDescriptionOnly_ShouldUseDescription()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Description: "Order operations."),
            new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().ContainSingle(tag => tag.Name == "Orders" && tag.Description == "Order operations.");
    }

    [Fact]
    public async Task TransformAsync_ShouldMergeMultipleGroupMetadataRecords()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Summary: "Orders"),
            new GroupOpenApiMetadata(Description: "Order operations."),
            new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().ContainSingle(tag => tag.Name == "Orders" && tag.Description == "**Orders**\n\nOrder operations.");
    }

    [Fact]
    public async Task TransformAsync_WithoutGroupMetadata_ShouldDoNothing()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithBlankGroupMetadata_ShouldDoNothing()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Summary: "   ", Description: null),
            new TestTagsMetadata("Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithoutTagsMetadata_ShouldDoNothing()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        ApiDescriptionGroup group = CreateGroup(new GroupOpenApiMetadata(Summary: "Orders"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_ShouldFillEmptyTagDescriptionAndPreserveFilledOnes()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument
        {
            Tags = new HashSet<OpenApiTag>
            {
                new() { Name = "Orders", Description = string.Empty },
                new() { Name = "Payments", Description = "Existing description." },
            },
        };

        ApiDescriptionGroup group = CreateGroup(
            new GroupOpenApiMetadata(Summary: "Orders"),
            new TestTagsMetadata("Orders", "Payments", "Shipping"));

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().Contain(tag => tag.Name == "Orders" && tag.Description == "Orders");
        document.Tags.Should().Contain(tag => tag.Name == "Payments" && tag.Description == "Existing description.");
        document.Tags.Should().Contain(tag => tag.Name == "Shipping" && tag.Description == "Orders");
    }

    [Fact]
    public async Task TransformAsync_WhenEndpointMetadataIsNull_ShouldDoNothing()
    {
        // Arrange
        var transformer = new GroupTagsDocumentTransformer();
        var document = new OpenApiDocument();
        var description = new ApiDescription
        {
            ActionDescriptor = new ActionDescriptor { EndpointMetadata = null! },
        };
        var group = new ApiDescriptionGroup("v1", [description]);

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider, [group]), default);

        // Assert
        document.Tags.Should().BeNull();
    }

    private static ApiDescriptionGroup CreateGroup(params object[] metadata)
    {
        var description = new ApiDescription
        {
            ActionDescriptor = new ActionDescriptor { EndpointMetadata = new List<object>(metadata) },
        };

        return new ApiDescriptionGroup("v1", [description]);
    }
}
