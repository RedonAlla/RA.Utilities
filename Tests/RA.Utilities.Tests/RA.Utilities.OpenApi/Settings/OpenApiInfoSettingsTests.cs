using System;
using FluentAssertions;
using RA.Utilities.OpenApi.Settings;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Settings;

/// <summary>
/// Contains unit tests for the <see cref="OpenApiInfoSettings"/>, <see cref="OpenApiContactSettings"/>,
/// and <see cref="OpenApiLicenseSettings"/> classes.
/// </summary>
public class OpenApiInfoSettingsTests
{
    [Fact]
    public void OpenApiInfoSettings_ShouldProvideDefaultsAndRoundTripValues()
    {
        // Arrange
        var settings = new OpenApiInfoSettings();
        var contact = new OpenApiContactSettings
        {
            Name = "Support",
            Email = "support@example.com",
            Url = new Uri("https://example.com/support"),
        };
        var license = new OpenApiLicenseSettings
        {
            Name = "MIT",
            Identifier = "MIT",
            Url = new Uri("https://example.com/license"),
        };

        // Act
        OpenApiInfoSettings.AppSettingsKey.Should().Be("OpenApiInfoSettings");
        settings.UiReferenceEndpoint.Should().Be("/");
        settings.Title.Should().BeNull();
        settings.Summary.Should().BeNull();
        settings.Description.Should().BeNull();
        settings.Version.Should().BeNull();
        settings.TermsOfService.Should().BeNull();
        settings.Contact.Should().BeNull();
        settings.License.Should().BeNull();

        settings.UiReferenceEndpoint = "/docs";
        settings.Title = "Payments API";
        settings.Summary = "Summary";
        settings.Description = "Description";
        settings.Version = "2.0.0";
        settings.TermsOfService = new Uri("https://example.com/terms");
        settings.Contact = contact;
        settings.License = license;

        // Assert
        settings.UiReferenceEndpoint.Should().Be("/docs");
        settings.Title.Should().Be("Payments API");
        settings.Summary.Should().Be("Summary");
        settings.Description.Should().Be("Description");
        settings.Version.Should().Be("2.0.0");
        settings.TermsOfService.Should().Be(new Uri("https://example.com/terms"));
        settings.Contact.Should().BeSameAs(contact);
        settings.License.Should().BeSameAs(license);

        contact.Name.Should().Be("Support");
        contact.Email.Should().Be("support@example.com");
        contact.Url.Should().Be(new Uri("https://example.com/support"));
        license.Name.Should().Be("MIT");
        license.Identifier.Should().Be("MIT");
        license.Url.Should().Be(new Uri("https://example.com/license"));
    }
}
