# Release Notes for RA.Utilities.OpenApi

## Version 10.3.2
![Date Badge](https://img.shields.io/badge/Publish-08%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.3.2-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.3.2)

Numeric FluentValidation range rules now produce valid `minimum` / `maximum` and `exclusiveMinimum` / `exclusiveMaximum` schema constraints instead of dropping the bound.

### 🔧 Fixes

* **`FluentValidationSchemaTransformer` numeric bounds are no longer lost**: `InclusiveBetween` / `GreaterThanOrEqualTo` / `LessThanOrEqualTo` now set `minimum` / `maximum`, and `ExclusiveBetween` / `GreaterThan` / `LessThan` now set `exclusiveMinimum` / `exclusiveMaximum` to the bound value. Previously the transformer wrote `"true"` / `"false"` strings into the exclusive properties; in `Microsoft.OpenApi` 2.x those properties hold the exclusive bound value, so setting them caused the sibling `Minimum` / `Maximum` getter to return `null` and the constraint disappeared from generated documents.

### 📝 Notes

* No public API changes; only the generated schema constraints change.
* OpenAPI 3.1 output now uses numeric `exclusiveMinimum` / `exclusiveMaximum`; `Microsoft.OpenApi` down-levels them to `minimum` / `maximum` plus `exclusiveMinimum` / `exclusiveMaximum: true` for OpenAPI 3.0 and 2.0.

## Version 10.3.1
![Date Badge](https://img.shields.io/badge/Publish-01%20November%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.3.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.3.1)

`AddRequestExample()` and `AddResponseExample()` now create the media type's `Examples` dictionary when it is empty, so examples are no longer silently dropped for operations that had none.

### 🔧 Fixes

* **`AddRequestExample()` / `AddResponseExample()` no longer drop examples**: Both methods previously required `OpenApiMediaType.Examples` to be already initialized, so an example added to a media type without existing examples was silently ignored — the usual state of a freshly generated document. The dictionary is now created on demand and the example is added.

### ⚠️ Behavior Change

* **`AddResponseExample()` throws when the target response is absent**: The method now dereferences `operation.Responses` and `OpenApiResponse.Content` directly. The call throws `NullReferenceException` when `operation.Responses` is `null`, or when the response for the requested status code has no `Content` entry for the media type. When `Responses` exists but has no entry for the status code, the method still returns without adding anything. Add the response to the operation before attaching an example to it.

### 📝 Notes

* No public API changes; behavior only.
* `AddRequestExample()` keeps its null-safe navigation: a missing request body, media type, or content entry is skipped silently.

## Version 10.3.0
![Date Badge](https://img.shields.io/badge/Publish-28%20October%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.3.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.3.0)

### ✨ New Features

* **Added `WithGroupSummary()` and `WithGroupDescription()` on `RouteGroupBuilder`**: Group-level documentation conventions. Every endpoint in the group (including nested groups) inherits the metadata, so a group is described once instead of repeating `WithSummary()` / `WithDescription()` on every operation. The summary is rendered as the bold heading of the tag description, the description as its body.
* **Added `GroupTagsDocumentTransformer`**: Projects the group metadata onto the OpenAPI tags carried by the group's endpoints. Tags without a description are populated; existing tag descriptions are never overwritten, and endpoint-level summary/description metadata is left untouched.
* **Added `AddGroupTagsDocumentTransformer(IDictionary<string, string> tags)`**: Registers the transformer standalone.
* **`AddDefaultsDocumentTransformer()` now registers `GroupTagsDocumentTransformer`**, so the default setup writes group documentation without additional configuration.

### 📝 Notes

* Group text is written only to tags the endpoints actually carry (via `WithTags(...)`). A group without tags produces no tag description.
* The `tags` argument of `AddGroupTagsDocumentTransformer` is required by the current signature but ignored — group text comes from the route group's metadata.
* No breaking changes; output is unchanged for APIs that do not use `WithGroupSummary()` / `WithGroupDescription()`.

## Version 10.2.1
![Date Badge](https://img.shields.io/badge/Publish-19%20October%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.2.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.2.1)

Dependency updates only — no API or behavior changes.

### 📝 Improvements

* **Microsoft.AspNetCore.OpenApi 10.0.12 → 10.0.13**.
* **Microsoft.OpenApi 2.12.2 → 2.13.0** (stays on the 2.x line required by `Microsoft.AspNetCore.OpenApi` 10.x).
* **FluentValidation 12.1.1 → 12.2.0**.

## Version 10.2.0
![Date Badge](https://img.shields.io/badge/Publish-18%20October%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.2.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.2.0)

### ✨ New Features

* **Added `ValueObjectSchemaTransformer`**: Documents the validation constraints enforced by the value objects from `RA.Utilities.Core.ValueObjects`, which the OpenAPI generator cannot infer from their validating constructors.
    * `Email` — `string`, `format: email`, pattern, `minLength: 1`, `maxLength: 254`.
    * `Currency` — `string`, pattern, `minLength: 3`, `maxLength: 3`.
    * `SSN` — `string`, pattern, `minLength: 10`, `maxLength: 10`.
    * `IBAN` — `string`, `format: iban`, pattern, `minLength: 13`, `maxLength: 34`.
    * `Money` — object description and example.
    * Every schema also receives a description and an example value.
* **Added `AddValueObjectSchemaTransformer()`** for registering the transformer standalone.
* **`DocumentInfoTransformer` now populates `Summary`**: `OpenApiInfoSettings.Summary` is applied to `document.Info.Summary`. Previously the setting was ignored and the document summary stayed unset.

### 📝 Improvements

* **`AddDefaultsDocumentTransformer()` now registers the value object schema transformer**, so APIs using the default setup document their value objects automatically.
* **Added a dependency on `RA.Utilities.Core.ValueObjects` 10.2.0.**
* **Response model dependency updated**: the package now references `RA.Utilities.Api.Response` 10.1.0, whose models moved from the `RA.Utilities.Api.Results` namespace to `RA.Utilities.Api.Response`. `DefaultResponsesOperationTransformer` resolves `ErrorResponse` from the new namespace. The OpenApi public API is unchanged; update `using` directives only if your custom transformers reference those models.

### ⚠️ Breaking Change

* **`DependencyInjectionExtensions` renamed to `OpenApiOptionsExtensions`**: the static class holding all registration extension methods was renamed, and its methods are now declared as C# 14 extension members on `OpenApiOptions`. The namespace (`RA.Utilities.OpenApi.Extensions`), method names, signatures, and extension-method call sites are unchanged — only class-name references break (`typeof(DependencyInjectionExtensions)`, static calls, reflection).

### 📝 Notes

* The transformer is idempotent, so registering it both through `AddDefaultsDocumentTransformer()` and `AddValueObjectSchemaTransformer()` is safe.
* The release is backward compatible; existing OpenAPI output is unchanged except for the enriched value object schemas.

## Version 10.1.0
![Date Badge](https://img.shields.io/badge/Publish-11%20October%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.1.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.1.0)

### ✨ New Features

* **Added `HealthChecksDocumentTransformer`**: Documents the health check endpoints in the OpenAPI document. Endpoints mapped by `MapHealthChecks` carry no API metadata, so the OpenAPI generator never includes them; this transformer adds them explicitly.
    * Adds `GET /health` — the aggregate health status of the service together with the result of each registered health check, returned as `application/json` with `200` and `503` responses.
    * Adds `GET /alive` — the liveness state as plain text (`Healthy`, `Degraded` or `Unhealthy`), based on the health checks tagged with `live`, returned as `text/plain` with `200` and `503` responses.
    * Adds the `HealthCheckReport` and `HealthCheckEntry` component schemas and a `Health` tag with a description.
    * Registration is idempotent — paths, schemas and tags already present in the document are left untouched.
* **`AddDefaultsDocumentTransformer()` now includes the health checks transformer**, registered after `BearerSecurityDocumentTransformer` so that no security scheme is applied to the health check operations. They must stay reachable without authentication.
* **Added the `AddHealthChecksDocumentTransformer(IDictionary<string, string> tags)` extension method** for registering the transformer standalone.

### ⚠️ Known Issue

`AddHealthChecksDocumentTransformer(tags)` currently registers `HeadersParameterTransformer` instead of `HealthChecksDocumentTransformer`, and the `tags` argument is ignored. Use `AddDefaultsDocumentTransformer()` to document the health check endpoints until this is corrected.

## Version 10.0.11
![Date Badge](https://img.shields.io/badge/Publish-07%20August%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.11-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.11)

### 🔧 Fixes & Improvements

* **Fixed `AddDefaultsDocumentTransformer` null handling**: Now throws `ArgumentNullException` immediately instead of silently skipping all transformers when options are null.
* **Fixed `DefaultResponsesOperationTransformer` duplicate guard**: The dedup check now correctly uses the response key `"500"` instead of `nameof(Response<>)`, preventing the 500 response from being added on every invocation.
* **Fixed `OpenApiOperationUtilities.AddResponseExample` null reference**: Replaced `operation.Responses!` with `operation.Responses?` to handle null responses safely.
* **Fixed `FluentValidationSchemaTransformer` boolean formatting**: `ExclusiveMinimum`/`ExclusiveMaximum` now use lowercase `"true"`/`"false"` string literals instead of culture-dependent `bool.ToString()`.
* **Fixed `EnumXmlSchemaTransformer` re-lock bug**: When the XML file doesn't exist, the null result is now cached to avoid re-entering the lock on every call.
* **Fixed `PolymorphismDocumentTransformer` array construction**: Simplified verbose `new[]` + `CopyTo` to a collection expression.
* **Fixed `HeadersParameterSettings` non-deterministic defaults**: Replaced `Guid.NewGuid()` with a fixed example GUID for consistent documentation snapshots.
* **Fixed filename typo**: `DepenenceInjectionExtensions.cs` → `DependencyInjectionExtensions.cs`.
* **Removed commented-out code** from `DocumentInfoTransformer`.
* **Added null guard** to `TagOperationTransformer` constructor.
* **Added defaults** to `OpenApiExampleModel` non-nullable properties.
* **Renamed `OpenApiResponseExample.StatusCodes`** → `StatusCode` (single int, not a collection).
* **Normalized `.csproj` indentation** to 2-space.
* **Added `InternalsVisibleTo`** for the test project.

### ⚠️ Breaking Change

`OpenApiResponseExample.StatusCodes` → `OpenApiResponseExample.StatusCode`. Update any code that sets or reads the old property name.

## Version 10.0.8
![Date Badge](https://img.shields.io/badge/Publish-25%20April%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.8-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.8)

### 🚀 Improvements

*   **Serialization**: Updated `OpenApiOperationUtilities` to use `JsonNamingPolicy.CamelCase` when serializing OpenAPI examples. This ensures that request and response examples in the documentation follow standard API naming conventions.

---

## Version 10.0.7
![Date Badge](https://img.shields.io/badge/Publish-24%20March%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.7-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.7)

### ✨ New Features

#### Tag Descriptions Transformer

Introduced `TagOperationTransformer`, a new document transformer that allows you to add or update descriptions for OpenAPI tags. This is particularly useful for documenting controller groups without cluttering the code with attributes.

You can register it using the `AddTagOperationTransformer` extension method:

```csharp
builder.Services.AddOpenApi(options =>
{
    options.AddTagOperationTransformer(new Dictionary<string, string>
    {
        { "Products", "Operations related to product management." },
        { "Orders", "Operations for processing customer orders." }
    });
});
```

### 🚀 Improvements

*   **Performance**: Optimized `TagOperationTransformer` to reduce allocations and handle empty tag lists efficiently.
*   **Documentation**: Added comprehensive XML documentation to the transformer and extension methods.

---

## Version 10.0.6
![Date Badge](https://img.shields.io/badge/Publish-08%20January%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.6-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.6)

[#e93b779](https://github.com/RedonAlla/RA.Utilities/commit/e93b77985552f1e5400573e9aa792a0d78c996c2) Update version to `10.0.6` and correct example serialization in `OpenApiOperationUtilities`

## Version 10.0.5
![Date Badge](https://img.shields.io/badge/Publish-23%20December%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.5-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.5)

### ✨ New Features

This release enhances the `OpenApiOperationUtilities` class by introducing two new methods for adding multiple examples to an OpenAPI operation at once. These helpers streamline the process of documenting various request or response scenarios, making your API documentation more comprehensive.

- **`AddRequestExamples(...)`**: Adds multiple request examples to the specified OpenApi operation.
- **`AddResponseExamples(...)`**: Adds multiple response examples to the specified OpenApi operation.

---

## Version 10.0.3
![Date Badge](https://img.shields.io/badge/Publish-17%20December%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.3-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.3)

### 🐞 Bug fix

The extension method for registering the polymorphism transformer has been fixed and improved.
It now correctly accepts parameters for configuration.

| Parameter | Description |
| --------- | ----------- |
| `T` (generic type parameter) | The base type for polymorphism. The schema name is derived from this type (e.g., `nameof(T)`). |
| `typesToInclude` | A dictionary mapping schema names to their corresponding types to include in the polymorphic schema. |
| `discriminatorPropertyName` | The name of the discriminator property. ***Defaults to "Type".*** |

**Before:**
```csharp
public static OpenApiOptions AddPolymorphismSchemaFilter(this OpenApiOptions options) =>
        options.AddDocumentTransformer<PolymorphismSchemaFilter>();
```
**now:**
```csharp
    public static OpenApiOptions AddPolymorphismDocumentTransformer<T>(this OpenApiOptions options, Dictionary<string, Type> typesToInclude, string discriminatorPropertyName = "Type") =>
        options.AddDocumentTransformer(new PolymorphismDocumentTransformer(nameof(T), typesToInclude, discriminatorPropertyName));
```

### 💥 Breaking changes

#### 🏗️ Architectural Changes
The following transformers have been made internal to enforce a consistent registration pattern:
- `BearerSecurityDocumentTransformer`
- `DocumentInfoTransformer`
- `HeadersParameterTransformer`
- `PolymorphismDocumentTransformer`
- `DefaultResponsesOperationTransformer`

:::info

They must now be registered using their corresponding extension methods provided in `DependencyInjectionExtensions`.
This change simplifies setup and reduces the chance of misconfiguration.

:::

#### 🔏 Renaming
* `BearerSecuritySchemeTransformer` => `BearerSecurityDocumentTransformer`
* `PolymorphismSchemaFilter` => `PolymorphismDocumentTransformer`

Changing: `BearerSecurityDocumentTransformer`, `DocumentInfoTransformer`, `HeadersParameterTransformer`, `PolymorphismDocumentTransformer`
`DefaultResponsesOperationTransformer` each mean you now can only those thought extensions method inside `DependencyInjectionExtensions`

---

## Version 10.0.2
![Date Badge](https://img.shields.io/badge/Publish-17%20December%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.2-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.2)

### ✨ New Features

#### OpenAPI Schema Enrichment from FluentValidation Rules

You can now automatically reflect your `FluentValidation` rules in your OpenAPI schema. The new `FluentValidationSchemaTransformer` inspects your validators and applies corresponding constraints to your model properties.

#### Key Benefits:

* **Single Source of Truth**: Your validation rules defined in C# are now the single source of truth, and your API documentation will always stay in sync.
* **Improved API Usability**: API consumers can see constraints like required fields, length limits, and patterns directly in the documentation, leading to fewer invalid requests.

#### Supported Rules:

* `NotNull` / `NotEmpty` -> Marks the property as required.
* `Length` / `MinimumLength` / `MaximumLength` -> Sets `minLength` and `maxLength`.
* `Matches` (Regular Expression) -> Sets the `pattern`.
* `GreaterThan` / `GreaterThanOrEqualTo` / `LessThan` / `LessThanOrEqualTo` -> Sets `minimum`, `maximum`, `exclusiveMinimum`, and `exclusiveMaximum`.
* `InclusiveBetween` / `ExclusiveBetween` -> Sets `minimum`, `maximum`, and the corresponding exclusive flags.
* `EmailAddress` -> Sets the format to `email`.
* `CreditCard` -> Sets the format to `credit-card`.

**How to use it**: Simply call the `AddFluentValidationRules()` extension method when configuring your OpenAPI services.

```csharp
// In Program.cs
builder.Services.AddOpenApi(options =>
{
    // ... other configurations
    options.AddFluentValidationRules();
});
```

#### OpenAPI Enum Descriptions from XML Documentation
The new `EnumXmlSchemaTransformer` enhances your enums in the OpenAPI schema by appending a markdown table with the descriptions from your XML documentation comments.

#### Key Benefits:

* **Clearer Enum Definitions**: Provides clear, human-readable descriptions for each enum value directly in the API documentation.
* **Reduces Ambiguity**: Helps consumers understand the meaning of each enum value without having to look at the source code.

**Example Output**: If you have an enum with XML comments, the transformer will append a table like this to the schema's description:

| Value	| Description |
| ----- | ----------- |
| Value1 | This is the first value. |
| Value2 | This is the second value. |

**How to use it**: First, ensure your project is configured to generate an XML documentation file. Then, use the `AddEnumXmlDescriptionTransformer()` extension method, providing the path to the XML file.

```csharp
// In Program.cs
var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

builder.Services.AddOpenApi(options =>
{
    // ... other configurations
    options.AddEnumXmlDescriptionTransformer(xmlPath);
});
```

---

## Version 10.0.1
![Date Badge](https://img.shields.io/badge/Publish-12%20December%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.1)

Add `DefaultResponsesOperationTransformer` and `PolymorphismDocumentTransformer` for enhanced OpenAPI document transformation.

### `DefaultResponsesOperationTransformer`

This operation transformer automatically adds standardized OpenAPI responses for common HTTP status codes for  `500`.
It uses the response models from `RA.Utilities.Api.Results` to generate the schema for these error responses.

This transformer is an `IOpenApiOperationTransformer`, meaning it applies to each API operation individually.
It is a more targeted alternative to the `BearerSecurityDocumentTransformer`.

**What it does:**

1.  **Standardizes Error Responses**: Ensures that your OpenAPI documentation accurately reflects the structured error responses (`ErrorResponse`) that your API produces.
2.  **Reduces Annotations**: Eliminates the need to manually add `[ProducesResponseType]` attributes for these common errors on every single endpoint.
3.  **Operation-Level Granularity**: As an `IOpenApiOperationTransformer`, it integrates seamlessly with Swashbuckle's operation-level processing pipeline.

### `PolymorphismDocumentTransformer`

This schema filter enhances the OpenAPI documentation for APIs that use polymorphic types (i.e., base classes with multiple derived classes). It correctly represents the inheritance structure in the generated schema, making it understandable for clients and tools like NSwag or AutoRest.

**What it does:**

1.  **Identifies Polymorphic Types**: It detects when a base type is used in an API and finds all its derived types within the loaded assemblies.
2.  **Adds `oneOf` Schema**: It modifies the base type's schema to use the `oneOf` keyword, listing all the derived types. This allows API clients to understand that the response or request body can be one of several concrete implementations.
3.  **Enables Code Generation**: Fixes issues with client-side code generation where polymorphic types would otherwise be ignored or misinterpreted.

## Version 10.0.0
![Date Badge](https://img.shields.io/badge/Publish-23%20November%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.0)

Updated the project version from `10.0.0-rc.2` to `10.0.0`, indicating a transition from release candidate to official stable release. This change suggests that the OpenAPI utilities have reached a level of stability and feature completeness deemed ready for production use


## Version 10.0.0-rc.2
![Date Badge](https://img.shields.io/badge/Publish-18%20October%202025-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0--rc.2-orange?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.OpenApi/10.0.0-rc.2)

This release of `RA.Utilities.OpenApi` provides a robust set of tools to enhance and customize OpenAPI (Swagger) documentation in ASP.NET Core applications. It automates common modifications to your generated OpenAPI specification, reducing boilerplate and enforcing consistency.

### ✨ Key Features

*   **`DocumentInfoTransformer`**: Populates the top-level `info` object of your OpenAPI document (title, version, description, etc.) directly from your `appsettings.json` configuration, allowing you to update documentation details without code changes.

*   **`BearerSecuritySchemeTransformer`**: Automatically adds a "Bearer" security scheme to your OpenAPI document when JWT authentication is detected, enabling the "Authorize" button in Swagger UI for testing protected endpoints.

*   **`HeadersParameterTransformer`**: Adds common, configurable headers (like `x-request-id`) to every API operation, ensuring consistent documentation for tracing and correlation in distributed systems.

*   **`BearerSecurityDocumentTransformer`**: Automatically adds standardized OpenAPI security scheme for JWT Bearer authentication, enabling the "Authorize" button in Swagger UI for testing protected endpoints.

*   **Simplified Setup**: Includes an `AddDefaultsDocumentTransformer()` extension method to register the most common transformers (`DocumentInfo`, `BearerSecurityScheme`, and `HeadersParameter`) with a single line of code.

*   **Configuration-Driven**: All transformers are configurable via `appsettings.json` using strongly-typed settings classes (`OpenApiInfoSettings`, `HeadersParameterSettings`), keeping your application code clean and focused.

### 🚀 Getting Started

1.  **Configure Settings**: Add `OpenApiInfoSettings` and `OpenApiHeaders` sections to your `appsettings.json`.
2.  **Register Services**: In `Program.cs`, configure the settings classes:
    ```csharp
    builder.Services.Configure<OpenApiInfoSettings>(builder.Configuration.GetSection(OpenApiInfoSettings.AppSettingsKey));
    builder.Services.Configure<HeadersParameterSettings>(builder.Configuration.GetSection("OpenApiHeaders"));
    ```
3.  **Add Transformers**: Use the extension methods to register the transformers:
    ```csharp
    builder.Services.AddOpenApi()
        .AddDefaultsDocumentTransformer(); // Adds Info, Bearer, and Headers transformers
    
    // Register other transformers individually
    builder.Services.AddOpenApiDocumentTransformer<BearerSecurityDocumentTransformer>();
    ```
4.  **Map Endpoints**: Finally, map the OpenAPI endpoints in your request pipeline:
    ```csharp
    app.MapOpenApi();
    ```
