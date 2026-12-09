using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi;

/// <summary>
/// Provides helpers for constructing the ASP.NET Core OpenAPI transformer contexts in unit tests.
/// </summary>
internal static class OpenApiTestHelpers
{
    /// <summary>
    /// Creates a service provider with the OpenAPI schema generation services registered.
    /// </summary>
    /// <param name="configure">An optional callback used to register additional services.</param>
    /// <returns>The configured service provider.</returns>
    internal static ServiceProvider CreateServiceProvider(Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();
        services.AddOpenApi();
        configure?.Invoke(services);
        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Creates a document transformer context.
    /// </summary>
    /// <param name="applicationServices">The application services used by the transformer, if any.</param>
    /// <param name="descriptionGroups">The API description groups of the document.</param>
    /// <returns>The created context.</returns>
    internal static OpenApiDocumentTransformerContext CreateDocumentContext(
        IServiceProvider? applicationServices = null,
        IReadOnlyList<ApiDescriptionGroup>? descriptionGroups = null)
    {
        return new OpenApiDocumentTransformerContext
        {
            DocumentName = "v1",
            DescriptionGroups = descriptionGroups ?? [],
            ApplicationServices = applicationServices!,
        };
    }

    /// <summary>
    /// Creates an operation transformer context.
    /// </summary>
    /// <param name="applicationServices">The application services used by the transformer.</param>
    /// <param name="description">The API description of the operation.</param>
    /// <param name="document">The document that contains the operation.</param>
    /// <returns>The created context.</returns>
    internal static OpenApiOperationTransformerContext CreateOperationContext(
        IServiceProvider applicationServices,
        ApiDescription? description = null,
        OpenApiDocument? document = null)
    {
        return new OpenApiOperationTransformerContext
        {
            DocumentName = "v1",
            Description = description ?? new ApiDescription(),
            ApplicationServices = applicationServices,
            Document = document ?? new OpenApiDocument(),
        };
    }

    /// <summary>
    /// Creates a schema transformer context for the given type.
    /// </summary>
    /// <param name="type">The JSON type of the schema.</param>
    /// <param name="parameterDescription">The parameter description bound to the schema, if any.</param>
    /// <returns>The created context.</returns>
    internal static OpenApiSchemaTransformerContext CreateSchemaContext(
        Type type,
        ApiParameterDescription? parameterDescription = null)
    {
        return new OpenApiSchemaTransformerContext
        {
            DocumentName = "v1",
            JsonTypeInfo = GetJsonTypeInfo(type),
            JsonPropertyInfo = null!,
            ParameterDescription = parameterDescription,
            ApplicationServices = EmptyServiceProvider.Instance,
        };
    }

    /// <summary>
    /// Resolves the JSON type information for the given type using the reflection resolver.
    /// </summary>
    /// <param name="type">The type to resolve.</param>
    /// <returns>The resolved <see cref="JsonTypeInfo"/>.</returns>
    internal static JsonTypeInfo GetJsonTypeInfo(Type type)
    {
        return new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver() }.GetTypeInfo(type);
    }

    /// <summary>
    /// Creates a document that contains a single GET operation.
    /// </summary>
    /// <param name="path">The path of the operation.</param>
    /// <param name="operation">The operation to add, or a new empty operation if not supplied.</param>
    /// <returns>The created document.</returns>
    internal static OpenApiDocument CreateDocumentWithGetOperation(string path = "/api/test", OpenApiOperation? operation = null)
    {
        var document = new OpenApiDocument();
        document.Paths[path] = new OpenApiPathItem
        {
            Operations = new Dictionary<HttpMethod, OpenApiOperation>
            {
                [HttpMethod.Get] = operation ?? new OpenApiOperation(),
            },
        };
        return document;
    }

    private sealed class EmptyServiceProvider : IServiceProvider
    {
        internal static EmptyServiceProvider Instance { get; } = new();

        public object? GetService(Type serviceType) => null;
    }
}

/// <summary>
/// A test implementation of <see cref="ITagsMetadata"/>.
/// </summary>
internal sealed class TestTagsMetadata : ITagsMetadata
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestTagsMetadata"/> class.
    /// </summary>
    /// <param name="tags">The tags exposed by the metadata.</param>
    public TestTagsMetadata(params string[] tags)
    {
        Tags = tags;
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> Tags { get; }
}
