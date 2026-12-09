using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.DocumentTransformers;
using RA.Utilities.OpenApi.Settings;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.DocumentTransformers;

/// <summary>
/// Contains unit tests for the <see cref="HeadersParameterTransformer"/> class.
/// </summary>
public class HeadersParameterTransformerTests
{
    [Fact]
    public async Task TransformAsync_WithNullOptions_ShouldApplyDefaultHeaders()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(null!);
        OpenApiDocument document = CreateDocumentWithResponse();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Parameters.Should().ContainSingle(parameter => parameter.Name == "x-request-id");
        var requestParameter = (OpenApiParameter)operation.Parameters[0];
        requestParameter.In.Should().Be(ParameterLocation.Header);
        requestParameter.Required.Should().BeTrue();
        requestParameter.Schema!.Format.Should().Be("uuid");
        requestParameter.Schema.Examples.Should().ContainSingle();

        var response = (OpenApiResponse)operation.Responses!["200"];
        response.Headers.Should().ContainKeys("x-request-id", "trace-id");
    }

    [Fact]
    public async Task TransformAsync_ShouldAddConfiguredHeadersAndSkipInvalidOnes()
    {
        // Arrange
        var settings = new HeadersParameterSettings
        {
            RequestHeaders =
            [
                new HeaderDefinition
                {
                    Name = "x-tenant",
                    Description = "Tenant identifier.",
                    Required = false,
                    Type = JsonSchemaType.String,
                    Format = "uuid",
                    Value = "3fa85f64-5717-4562-b3fc-2c963f66afa6",
                },
                new HeaderDefinition { Name = string.Empty },
                new HeaderDefinition { Name = "x-no-value" },
            ],
            ResponseHeaders =
            [
                new HeaderDefinition { Name = "x-response", Description = "Response header." },
                new HeaderDefinition { Name = string.Empty },
            ],
        };

        var transformer = new HeadersParameterTransformer(Options.Create(settings));
        OpenApiDocument document = CreateDocumentWithResponse();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Parameters.Should().HaveCount(2);
        var tenantParameter = (OpenApiParameter)operation.Parameters[0];
        tenantParameter.Name.Should().Be("x-tenant");
        tenantParameter.Required.Should().BeFalse();
        tenantParameter.Description.Should().Be("Tenant identifier.");
        tenantParameter.Schema!.Examples.Should().ContainSingle();

        var noValueParameter = (OpenApiParameter)operation.Parameters[1];
        noValueParameter.Name.Should().Be("x-no-value");
        noValueParameter.Schema!.Examples.Should().BeNull();

        var response = (OpenApiResponse)operation.Responses!["200"];
        response.Headers.Should().ContainKey("x-response").WhoseValue.Description.Should().Be("Response header.");
        response.Headers.Should().HaveCount(1);
    }

    [Fact]
    public async Task TransformAsync_WhenRequestHeaderAlreadyExists_ShouldNotDuplicateIt()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [new HeaderDefinition { Name = "x-request-id" }],
            ResponseHeaders = [],
        }));

        OpenApiDocument document = CreateDocumentWithResponse();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];
        operation.Parameters =
        [
            new OpenApiParameter { Name = "x-request-id", In = ParameterLocation.Header },
        ];

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Parameters.Should().ContainSingle();
    }

    [Fact]
    public async Task TransformAsync_WhenResponseHeadersAlreadyExist_ShouldNotDuplicateThem()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [],
            ResponseHeaders = [new HeaderDefinition { Name = "x-request-id" }],
        }));

        OpenApiDocument document = new();
        document.Paths["/api/test"] = new OpenApiPathItem
        {
            Operations = new Dictionary<HttpMethod, OpenApiOperation>
            {
                [HttpMethod.Get] = new OpenApiOperation
                {
                    Responses = new OpenApiResponses
                    {
                        ["200"] = new OpenApiResponse
                        {
                            Headers = new Dictionary<string, IOpenApiHeader>
                            {
                                ["x-request-id"] = new OpenApiHeader(),
                            },
                        },
                    },
                },
            },
        };

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        var response = (OpenApiResponse)document.Paths["/api/test"].Operations![HttpMethod.Get].Responses!["200"];
        response.Headers.Should().ContainSingle();
    }

    [Fact]
    public async Task TransformAsync_WithNonOpenApiResponseWithoutHeaders_ShouldSkipResponse()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [],
            ResponseHeaders = [new HeaderDefinition { Name = "x-response" }],
        }));

        var operation = new OpenApiOperation { Responses = new OpenApiResponses() };
        operation.Responses["200"] = new HeadersNullResponse();

        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation(operation: operation);

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Responses["200"].Headers.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithOperationWithoutResponses_ShouldStillAddRequestHeaders()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [new HeaderDefinition { Name = "x-request-id" }],
            ResponseHeaders = [new HeaderDefinition { Name = "x-response" }],
        }));

        var operation = new OpenApiOperation { Responses = null };
        OpenApiDocument document = OpenApiTestHelpers.CreateDocumentWithGetOperation(operation: operation);

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Parameters.Should().ContainSingle(parameter => parameter.Name == "x-request-id");
    }

    [Fact]
    public async Task TransformAsync_WithNullOperation_ShouldSkipIt()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [new HeaderDefinition { Name = "x-request-id" }],
            ResponseHeaders = [new HeaderDefinition { Name = "x-response" }],
        }));

        var document = new OpenApiDocument();
        document.Paths["/api/test"] = new OpenApiPathItem
        {
            Operations = new Dictionary<HttpMethod, OpenApiOperation>
            {
                [HttpMethod.Get] = null!,
            },
        };

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        document.Paths["/api/test"].Operations![HttpMethod.Get].Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithNullOperations_ShouldSkipIt()
    {
        // Arrange
        var transformer = new HeadersParameterTransformer(Options.Create(new HeadersParameterSettings
        {
            RequestHeaders = [new HeaderDefinition { Name = "x-request-id" }],
            ResponseHeaders = [],
        }));

        OpenApiDocument document = CreateDocumentWithResponse();
        OpenApiOperation operation = document.Paths["/api/test"].Operations![HttpMethod.Get];
        document.Paths["/no-operations"] = new OpenApiPathItem { Operations = null! };

        // Act
        await transformer.TransformAsync(document, OpenApiTestHelpers.CreateDocumentContext(), default);

        // Assert
        operation.Parameters.Should().ContainSingle(parameter => parameter.Name == "x-request-id");
    }

    private static OpenApiDocument CreateDocumentWithResponse()
    {
        var operation = new OpenApiOperation
        {
            Responses = new OpenApiResponses
            {
                ["200"] = new OpenApiResponse { Content = new Dictionary<string, OpenApiMediaType>() },
            },
        };

        return OpenApiTestHelpers.CreateDocumentWithGetOperation(operation: operation);
    }

    private sealed class HeadersNullResponse : IOpenApiResponse
    {
        public string? Description { get; set; }

        public IDictionary<string, IOpenApiHeader>? Headers { get; set; }

        public IDictionary<string, OpenApiMediaType>? Content { get; set; } = new Dictionary<string, OpenApiMediaType>();

        public IDictionary<string, IOpenApiLink>? Links { get; set; } = new Dictionary<string, IOpenApiLink>();

        public IDictionary<string, IOpenApiExtension>? Extensions => null;

        public IOpenApiResponse CreateShallowCopy() => new HeadersNullResponse();

        public void SerializeAsV2(IOpenApiWriter writer)
        {
        }

        public void SerializeAsV3(IOpenApiWriter writer)
        {
        }

        public void SerializeAsV31(IOpenApiWriter writer)
        {
        }
    }
}
