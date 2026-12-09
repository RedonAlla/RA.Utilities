using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="BearerSecurityDocumentTransformer"/> class.
/// </summary>
public class BearerSecurityDocumentTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithoutAuthenticationProvider_ShouldDoNothing()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();

        using ServiceProvider provider = OpenApiTestHelpers.CreateServiceProvider();
        OpenApiDocumentTransformerContext context = OpenApiTestHelpers.CreateDocumentContext(provider);

        // Act
        await transformer.TransformAsync(document, context, default);

        // Assert
        document.Components!.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithBearerScheme_ShouldAddSecuritySchemeAndRequirements()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];

        using ServiceProvider provider = CreateProviderWithSchemes("Bearer");

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components!.Should().NotBeNull();
        document.Components.SecuritySchemes.Should().ContainKey("Bearer");

        var scheme = (OpenApiSecurityScheme)document.Components.SecuritySchemes["Bearer"];
        scheme.Type.Should().Be(SecuritySchemeType.Http);
        scheme.Scheme.Should().Be("Bearer");
        scheme.In.Should().Be(ParameterLocation.Header);
        scheme.BearerFormat.Should().Be("JWT");

        operation.Security.Should().ContainSingle();
        IOpenApiSecurityScheme requirementKey = operation.Security[0].Keys.Should().ContainSingle().Subject;
        requirementKey.Should().BeOfType<OpenApiSecuritySchemeReference>();
        ((OpenApiSecuritySchemeReference)requirementKey).Reference.Id.Should().Be("Bearer");
    }

    [Fact]
    public async Task TransformAsync_WithBearerTokenScheme_ShouldAddSecurityScheme()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();

        using ServiceProvider provider = CreateProviderWithSchemes("BearerToken");

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components!.SecuritySchemes.Should().ContainKey("Bearer");
    }

    [Fact]
    public async Task TransformAsync_WithoutBearerScheme_ShouldDoNothing()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();

        using ServiceProvider provider = CreateProviderWithSchemes("Cookies");

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components!.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WhenSchemeAlreadyExists_ShouldNotDuplicateSchemeOrRequirements()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();
        document.Components = new OpenApiComponents
        {
            SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["Bearer"] = new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "Bearer" },
            },
        };

        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];

        using ServiceProvider provider = CreateProviderWithSchemes("Bearer");

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components.SecuritySchemes.Should().ContainSingle();
        operation.Security.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithNullContext_ShouldDoNothing()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();

        // Act
        await transformer.TransformAsync(document, null!, default);

        // Assert
        document.Components!.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithNullOperations_ShouldSkipIt()
    {
        // Arrange
        var transformer = new BearerSecurityDocumentTransformer();
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];
        document.Paths["/no-operations"] = new OpenApiPathItem { Operations = null! };

        using ServiceProvider provider = CreateProviderWithSchemes("Bearer");

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(provider), default);

        // Assert
        document.Components!.SecuritySchemes.Should().ContainKey("Bearer");
        operation.Security.Should().ContainSingle();
    }

    private static ServiceProvider CreateProviderWithSchemes(params string[] schemeNames)
    {
        var schemeProvider = new AuthenticationSchemeProvider(Options.Create(new AuthenticationOptions()));
        foreach (string schemeName in schemeNames)
        {
            schemeProvider.AddScheme(new AuthenticationScheme(schemeName, schemeName, typeof(StubAuthenticationHandler)));
        }

        var services = new ServiceCollection();
        services.AddSingleton<IAuthenticationSchemeProvider>(schemeProvider);
        return services.BuildServiceProvider();
    }

    private sealed class StubAuthenticationHandler : IAuthenticationHandler
    {
        public Task InitializeAsync(AuthenticationScheme scheme, HttpContext context) => Task.CompletedTask;

        public Task<AuthenticateResult> AuthenticateAsync() => Task.FromResult(AuthenticateResult.NoResult());

        public Task ChallengeAsync(AuthenticationProperties? properties) => Task.CompletedTask;

        public Task ForbidAsync(AuthenticationProperties? properties) => Task.CompletedTask;
    }
}
