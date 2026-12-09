using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;
using RA.Utilities.OpenApi.Settings;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="DocumentInfoTransformer"/> class.
/// </summary>
public class DocumentInfoTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithAllSettings_ShouldPopulateInfo()
    {
        // Arrange
        var settings = new OpenApiInfoSettings
        {
            Title = "Payments API",
            Summary = "Payment processing endpoints.",
            Description = "A longer description of the payments API.",
            Version = "2.0.0",
            TermsOfService = new Uri("https://example.com/terms"),
            Contact = new OpenApiContactSettings
            {
                Name = "API Support",
                Email = "support@example.com",
                Url = new Uri("https://example.com/support"),
            },
            License = new OpenApiLicenseSettings
            {
                Name = "MIT",
                Url = new Uri("https://example.com/license"),
            },
        };

        var document = new OpenApiDocument();
        var transformer = new DocumentInfoTransformer(Options.Create(settings));

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Info.Title.Should().Be(settings.Title);
        document.Info.Summary.Should().Be(settings.Summary);
        document.Info.Description.Should().Be(settings.Description);
        document.Info.Version.Should().Be(settings.Version);
        document.Info.TermsOfService.Should().Be(settings.TermsOfService);
        document.Info.Contact.Should().NotBeNull();
        document.Info.Contact.Name.Should().Be(settings.Contact.Name);
        document.Info.Contact.Email.Should().Be(settings.Contact.Email);
        document.Info.Contact.Url.Should().Be(settings.Contact.Url);
        document.Info.License.Should().NotBeNull();
        document.Info.License.Name.Should().Be(settings.License.Name);
        document.Info.License.Url.Should().Be(settings.License.Url);
    }

    [Fact]
    public async Task TransformAsync_WithoutContactAndLicense_ShouldLeaveThemUntouched()
    {
        // Arrange
        var document = new OpenApiDocument();
        var transformer = new DocumentInfoTransformer(Options.Create(new OpenApiInfoSettings { Title = "Title" }));

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Info.Title.Should().Be("Title");
        document.Info.Contact.Should().BeNull();
        document.Info.License.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithNullOptions_ShouldKeepDocumentValues()
    {
        // Arrange
        var document = new OpenApiDocument();
        document.Info.Title = "Original title";
        document.Info.Version = "1.0.0";

        var transformer = new DocumentInfoTransformer(null!);

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Info.Title.Should().Be("Original title");
        document.Info.Version.Should().Be("1.0.0");
    }

    [Fact]
    public async Task TransformAsync_WithPartialContactAndLicense_ShouldMergeValues()
    {
        // Arrange
        var document = new OpenApiDocument();
        document.Info.Contact = new OpenApiContact { Name = "Existing contact" };
        document.Info.License = new OpenApiLicense { Name = "Existing license" };

        var settings = new OpenApiInfoSettings
        {
            Contact = new OpenApiContactSettings { Email = "new@example.com" },
            License = new OpenApiLicenseSettings { Url = new Uri("https://example.com/license") },
        };

        var transformer = new DocumentInfoTransformer(Options.Create(settings));

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Info.Contact.Name.Should().Be("Existing contact");
        document.Info.Contact.Email.Should().Be("new@example.com");
        document.Info.License.Name.Should().Be("Existing license");
        document.Info.License.Url.Should().Be(settings.License.Url);
    }

    [Fact]
    public async Task TransformAsync_WithMissingContactAndLicenseValues_ShouldKeepExistingValues()
    {
        // Arrange
        var document = new OpenApiDocument();
        document.Info.Contact = new OpenApiContact
        {
            Name = "Existing contact",
            Email = "existing@example.com",
            Url = new Uri("https://existing.example.com"),
        };
        document.Info.License = new OpenApiLicense
        {
            Name = "Existing license",
            Url = new Uri("https://existing-license.example.com"),
        };

        var settings = new OpenApiInfoSettings
        {
            Contact = new OpenApiContactSettings(),
            License = new OpenApiLicenseSettings(),
        };

        var transformer = new DocumentInfoTransformer(Options.Create(settings));

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Info.Contact.Name.Should().Be("Existing contact");
        document.Info.Contact.Email.Should().Be("existing@example.com");
        document.Info.Contact.Url.Should().Be(new Uri("https://existing.example.com"));
        document.Info.License.Name.Should().Be("Existing license");
        document.Info.License.Url.Should().Be(new Uri("https://existing-license.example.com"));
    }
}
