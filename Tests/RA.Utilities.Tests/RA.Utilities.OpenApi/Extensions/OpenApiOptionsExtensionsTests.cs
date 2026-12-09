using System;
using System.Collections.Generic;
using FluentAssertions;
using Microsoft.AspNetCore.OpenApi;
using RA.Utilities.OpenApi.Extensions;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Extensions;

/// <summary>
/// Contains unit tests for the <see cref="OpenApiOptionsExtensions"/> class.
/// </summary>
public class OpenApiOptionsExtensionsTests
{
    [Fact]
    public void AddDefaultsDocumentTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddDefaultsDocumentTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddValueObjectSchemaTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddValueObjectSchemaTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddFluentValidationRules_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddFluentValidationRules();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddEnumXmlDescriptionTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddEnumXmlDescriptionTransformer("docs.xml");

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddDefaultResponsesOperationTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddDefaultResponsesOperationTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddDocumentInfoTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddDocumentInfoTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddBearerSecurityDocumentTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddBearerSecurityDocumentTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddHeadersParameterTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddHeadersParameterTransformer();

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddPolymorphismDocumentTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();
        var typesToInclude = new Dictionary<string, Type> { ["Derived"] = typeof(DerivedModel) };

        // Act
        OpenApiOptions result = options.AddPolymorphismDocumentTransformer<BaseModel>(typesToInclude, "kind");

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddTagOperationTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddTagOperationTransformer(new Dictionary<string, string> { ["Orders"] = "Order operations." });

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddHealthChecksDocumentTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddHealthChecksDocumentTransformer(new Dictionary<string, string> { ["Health"] = "Health checks." });

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddGroupTagsDocumentTransformer_ShouldReturnSameOptions()
    {
        // Arrange
        var options = new OpenApiOptions();

        // Act
        OpenApiOptions result = options.AddGroupTagsDocumentTransformer(new Dictionary<string, string> { ["Orders"] = "Order operations." });

        // Assert
        result.Should().BeSameAs(options);
    }

    [Fact]
    public void AddDefaultsDocumentTransformer_WithNullOptions_ShouldThrow()
    {
        // Arrange
        OpenApiOptions? options = null;

        // Act
        Action act = () => options!.AddDefaultsDocumentTransformer();

        // Assert
        act.Should().Throw<ArgumentNullException>();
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
