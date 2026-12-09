using System.Net.Http;
using FluentAssertions;
using RA.Utilities.Integrations.Extensions;

namespace RA.Utilities.Integrations.Tests.Extensions;

/// <summary>
/// Contains unit tests for <see cref="HttpRequestOptionsExtensions.GetClientIpAddress"/>.
/// </summary>
public class HttpRequestOptionsExtensionsTests
{
    /// <summary>
    /// The option key used by ASP.NET Core hosting to store the <c>HttpContext</c>.
    /// </summary>
    private const string HttpContextKey = "MS_HttpContext";

    /// <summary>
    /// The option key used by WCF-hosted services to store the remote endpoint property.
    /// </summary>
    private const string RemoteEndpointKey = "System.ServiceModel.Channels.RemoteEndpointMessageProperty";

    /// <summary>
    /// Verifies that an options instance without IP-related values yields an empty string.
    /// </summary>
    [Fact]
    public void GetClientIpAddress_WithoutKnownOptions_ShouldReturnEmptyString()
    {
        // Arrange
        var options = new HttpRequestOptions();

        // Act
        string address = options.GetClientIpAddress();

        // Assert
        address.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that the ASP.NET Core <c>HttpContext</c> option wins and reports the request address.
    /// </summary>
    [Fact]
    public void GetClientIpAddress_WithHttpContextOption_ShouldReturnUserHostAddress()
    {
        // Arrange
        var options = new HttpRequestOptions();
        options.Set(
            new HttpRequestOptionsKey<object>(HttpContextKey),
            new FakeHttpContext { Request = new FakeHttpRequest { UserHostAddress = "10.0.0.1" } });

        // Act
        string address = options.GetClientIpAddress();

        // Assert
        address.Should().Be("10.0.0.1");
    }

    /// <summary>
    /// Verifies that the WCF remote endpoint option is used when no HTTP context is present.
    /// </summary>
    [Fact]
    public void GetClientIpAddress_WithRemoteEndpointOption_ShouldReturnAddress()
    {
        // Arrange
        var options = new HttpRequestOptions();
        options.Set(
            new HttpRequestOptionsKey<object>(RemoteEndpointKey),
            new FakeRemoteEndpoint { Address = "10.0.0.2" });

        // Act
        string address = options.GetClientIpAddress();

        // Assert
        address.Should().Be("10.0.0.2");
    }

    /// <summary>
    /// Verifies that a null HTTP context value falls through to the remote endpoint option.
    /// </summary>
    [Fact]
    public void GetClientIpAddress_WithNullHttpContextValue_ShouldFallThroughToRemoteEndpoint()
    {
        // Arrange
        var options = new HttpRequestOptions();
        options.Set<object?>(new HttpRequestOptionsKey<object?>(HttpContextKey), null);
        options.Set(
            new HttpRequestOptionsKey<object>(RemoteEndpointKey),
            new FakeRemoteEndpoint { Address = "10.0.0.3" });

        // Act
        string address = options.GetClientIpAddress();

        // Assert
        address.Should().Be("10.0.0.3");
    }

    /// <summary>
    /// Verifies that null values for both known options yield an empty string.
    /// </summary>
    [Fact]
    public void GetClientIpAddress_WithNullValuesForBothOptions_ShouldReturnEmptyString()
    {
        // Arrange
        var options = new HttpRequestOptions();
        options.Set<object?>(new HttpRequestOptionsKey<object?>(HttpContextKey), null);
        options.Set<object?>(new HttpRequestOptionsKey<object?>(RemoteEndpointKey), null);

        // Act
        string address = options.GetClientIpAddress();

        // Assert
        address.Should().BeEmpty();
    }

    /// <summary>
    /// A minimal stand-in for the ASP.NET Core <c>HttpContext</c> accessed dynamically.
    /// </summary>
    public sealed class FakeHttpContext
    {
        public FakeHttpRequest Request { get; init; } = new();
    }

    /// <summary>
    /// A minimal stand-in for the ASP.NET Core <c>HttpRequest</c> accessed dynamically.
    /// </summary>
    public sealed class FakeHttpRequest
    {
        public string UserHostAddress { get; init; } = string.Empty;
    }

    /// <summary>
    /// A minimal stand-in for the WCF remote endpoint message property accessed dynamically.
    /// </summary>
    public sealed class FakeRemoteEndpoint
    {
        public string Address { get; init; } = string.Empty;
    }
}
