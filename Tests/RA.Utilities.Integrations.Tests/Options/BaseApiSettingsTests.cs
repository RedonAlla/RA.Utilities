using System;
using FluentAssertions;
using RA.Utilities.Integrations.Options;

namespace RA.Utilities.Integrations.Tests.Options;

/// <summary>
/// Contains unit tests for the <see cref="BaseApiSettings{T}"/> class.
/// </summary>
public class BaseApiSettingsTests
{
    /// <summary>
    /// Verifies that the default values match the documented contract.
    /// </summary>
    [Fact]
    public void Defaults_ShouldMatchDocumentedContract()
    {
        // Act
        var settings = new TestApiSettings
        {
            BaseUrl = new Uri("https://api.example.com/"),
            Actions = "actions",
        };

        // Assert
        settings.BaseUrl.Should().Be(new Uri("https://api.example.com/"));
        settings.Actions.Should().Be("actions");
        settings.UseProxy.Should().BeFalse();
        settings.Timeout.Should().Be(200);
    }

    /// <summary>
    /// Verifies that all settings can be overridden through their setters.
    /// </summary>
    [Fact]
    public void Setters_ShouldOverrideDefaults()
    {
        // Act
        var settings = new TestApiSettings
        {
            BaseUrl = new Uri("https://other.example.com/"),
            Actions = "other",
            UseProxy = true,
            Timeout = 30,
        };

        // Assert
        settings.BaseUrl.Should().Be(new Uri("https://other.example.com/"));
        settings.Actions.Should().Be("other");
        settings.UseProxy.Should().BeTrue();
        settings.Timeout.Should().Be(30);
    }

    /// <summary>
    /// A concrete settings type used in the tests.
    /// </summary>
    public sealed class TestApiSettings : BaseApiSettings<string>
    {
    }
}
