using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RA.Utilities.Api.Extensions;
using RA.Utilities.Api.Middlewares;
using RA.Utilities.Api.Options;

namespace RA.Utilities.Tests.RA.Utilities.Api.Extensions;

/// <summary>
/// Contains unit tests for the default headers and request context logging registration helpers.
/// </summary>
public class DefaultHeadersExtensionsTests
{
    // =================================================================
    // AddDefaultHeadersMiddleware Tests
    // =================================================================

    [Fact]
    public void AddDefaultHeadersMiddleware_ShouldRegisterMiddleware()
    {
        // Arrange
        WebApplicationBuilder builder = WebApplication.CreateBuilder([]);

        // Act
        builder.Services.AddDefaultHeadersMiddleware();
        WebApplication app = builder.Build();

        // Assert
        app.Services.GetRequiredService<DefaultHeadersMiddleware>().Should().NotBeNull();
    }

    [Fact]
    public void AddDefaultHeadersMiddleware_WithConfigureOptions_ShouldApplySettings()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddDefaultHeadersMiddleware(options => options.PathsToIgnore.Add("/health"));
        using ServiceProvider provider = services.BuildServiceProvider();
        DefaultHeadersOptions resolved = provider.GetRequiredService<IOptions<DefaultHeadersOptions>>().Value;

        // Assert
        resolved.PathsToIgnore.Should().Contain("/health");
    }

    [Fact]
    public void AddDefaultHeadersMiddleware_ShouldReturnServiceCollection_ForFluentChaining()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        IServiceCollection result = services.AddDefaultHeadersMiddleware();

        // Assert
        result.Should().BeSameAs(services);
    }

    // =================================================================
    // UseDefaultHeadersMiddleware Tests
    // =================================================================

    [Fact]
    public void UseDefaultHeadersMiddleware_ShouldReturnIApplicationBuilder_ForFluentChaining()
    {
        // Arrange
        WebApplicationBuilder builder = WebApplication.CreateBuilder([]);
        builder.Services.AddDefaultHeadersMiddleware();
        WebApplication app = builder.Build();

        // Act
        IApplicationBuilder result = app.UseDefaultHeadersMiddleware();

        // Assert
        result.Should().BeSameAs(app);
    }

    // =================================================================
    // AddRequestContextLoggingMiddleware Tests
    // =================================================================

    [Fact]
    public void AddRequestContextLoggingMiddleware_ShouldRegisterMiddleware()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging();

        // Act
        services.AddRequestContextLoggingMiddleware();
        using ServiceProvider provider = services.BuildServiceProvider();

        // Assert
        provider.GetRequiredService<ContextLoggingMiddleware>().Should().NotBeNull();
    }

    // =================================================================
    // UseContextLoggingMiddleware Tests
    // =================================================================

    [Fact]
    public void UseContextLoggingMiddleware_ShouldReturnIApplicationBuilder_ForFluentChaining()
    {
        // Arrange
        WebApplicationBuilder builder = WebApplication.CreateBuilder([]);
        builder.Services.AddLogging();
        builder.Services.AddRequestContextLoggingMiddleware();
        WebApplication app = builder.Build();

        // Act
        IApplicationBuilder result = app.UseContextLoggingMiddleware();

        // Assert
        result.Should().BeSameAs(app);
    }
}
