---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Extensions
```

# ServiceCollectionExtensions

Registers the contract validators with the dependency injection container.

## Methods

| Method | Returns | Description |
|---|---|---|
| `AddContractsValidator()` | `IServiceCollection` | Registers all 21 contract validators as **scoped** `IValidator<T>` services and returns the same collection for chaining. |

`ServiceCollectionExtensions` is a `public static` class using a C# 14 `extension(IServiceCollection services)` block, so the method is called like an ordinary `IServiceCollection` extension.

## Registered Validators

Calling `AddContractsValidator()` adds one scoped descriptor per row:

| Contract | Validator |
|---|---|
| `ClusterContract` | `ClusterContractValidator` |
| `ClusterPatchContract` | `ClusterPatchContractValidator` |
| `ClusterMetadataEntryContract` | `ClusterMetadataEntryContractValidator` |
| `ClusterMetadataMergeContract` | `ClusterMetadataMergeContractValidator` |
| `RouteContract` | `RouteContractValidator` |
| `RouteMetadataEntryContract` | `RouteMetadataEntryContractValidator` |
| `RouteMetadataMergeContract` | `RouteMetadataMergeContractValidator` |
| `RouteTransformContract` | `RouteTransformContractValidator` |
| `RouteTransformUpdateContract` | `RouteTransformUpdateContractValidator` |
| `RouteTransformContract[]` | `RouteTransformsUpdateValidator` |
| `RouteHeaderBaseContract` | `RouteHeaderValidator` |
| `RouteHeaderUpdateContract` | `RouteHeaderUpdateContractValidator` |
| `RouteHeaderBaseContract[]` | `RouteHeadersUpdateValidator` |
| `RouteQueryParameterBaseContract` | `RouteQueryParameterContractValidator` |
| `RouteQueryParameterUpdateContract` | `RouteQueryParameterUpdateContractValidator` |
| `RouteQueryParameterBaseContract[]` | `RouteQueryParametersUpdateValidator` |
| `DestinationBaseContract` | `DestinationContractValidator` |
| `SessionAffinityBaseContract` | `SessionAffinityContractValidator` |
| `HealthCheckBaseContract` | `HealthCheckContractValidator` |
| `HttpClientBaseContract` | `HttpClientContractValidator` |
| `ForwarderRequestBaseContract` | `ForwarderContractValidator<ForwarderRequestBaseContract>` |

All validator implementation types are `internal`, and nested validators (`RouteMatchValidator`, `DestinationValidator`, `HealthCheckValidator`, and so on) are not registered separately — they run inside their parent contract's validator.

## Behavior

Calling `AddContractsValidator()`:

1. Adds scoped `IValidator<T>` descriptors only; it does **not** register any other service and does not resolve validators during registration.
2. Returns the same `IServiceCollection` so it can be chained with other registrations.
3. Is not idempotent: each call appends another full set of descriptors. Call it once at startup. `AddYarpUiServices()` from `RA.Utilities.Yarp.UI.Services` already calls it, so do not register it twice when using that package.
4. Leaves validation opt-in: apart from `IClusterMetadataService.MergeAsync` and `IRouteMetadataService.MergeAsync`,
   which validate their metadata merge contracts automatically, nothing validates contracts on deserialization or inside
   the UI CRUD services. Resolve `IValidator<T>` and call `ValidateAsync` in your endpoint or UI layer. Use
   `ValidateAsync` so the asynchronous rules in `ClusterContractValidator` (data-store uniqueness) and
   `RouteContractValidator` (authorization and CORS policies) run.

See [Validators](../Validators/index.mdx) for every rule, message, and nested validation flow.

## Requirements

The extension itself needs only `IServiceCollection`. Dependencies are resolved when a particular `IValidator<T>` is requested, so a host that resolves only validators without constructor dependencies needs none of the following.

| Requirement | Used by | Typically registered by |
|---|---|---|
| `IEnumerable<ILoadBalancingPolicy>` | `ClusterContractValidator`, `ClusterPatchContractValidator` | `AddReverseProxy()` |
| `IEnumerable<IAvailableDestinationsPolicy>` | `ClusterContractValidator`, `HealthCheckContractValidator` | `AddReverseProxy()` |
| `IEnumerable<IActiveHealthCheckPolicy>`, `IEnumerable<IPassiveHealthCheckPolicy>` | `ClusterContractValidator`, `HealthCheckContractValidator` | `AddReverseProxy()` |
| `IEnumerable<IAffinityFailurePolicy>` | `ClusterContractValidator`, `SessionAffinityContractValidator` | `AddReverseProxy()` |
| `IYarpDataStore` | `ClusterContractValidator` | `RA.Utilities.Yarp.EfSqlite` (`AddYarpSqliteDbContext(...)`) or your own store |
| `IAuthorizationPolicyProvider` | `RouteContractValidator` | `AddAuthorization()` |
| `ICorsPolicyProvider` | `RouteContractValidator` | `AddCors()` |
| `IOptionsMonitor<RequestTimeoutOptions>` | `RouteContractValidator` | `AddRequestTimeouts()` |
| `IOptionsMonitor<RateLimiterOptions>` | `RouteContractValidator` | `AddRateLimiter(...)` |
| `IOptionsMonitor<OutputCacheOptions>` | `RouteContractValidator` | `AddOutputCache()` |

`RouteHeaderValidator`, `RouteHeaderUpdateContractValidator`, `RouteHeadersUpdateValidator`, `RouteQueryParameterContractValidator`, `RouteQueryParameterUpdateContractValidator`, `RouteQueryParametersUpdateValidator`, `RouteTransformContractValidator`, `RouteTransformUpdateContractValidator`, `RouteTransformsUpdateValidator`, `RouteMetadataEntryContractValidator`, `RouteMetadataMergeContractValidator`, `ClusterMetadataEntryContractValidator`, `ClusterMetadataMergeContractValidator`, `DestinationContractValidator`, and `ForwarderContractValidator<ForwarderRequestBaseContract>` have no constructor dependencies.

:::note
Read the table as "the validator is constructible when these are registered". Registering the services above also provides the policy options the rule validators check against: timeout, rate limiter, and output cache policies named on a route must be registered in the host, or validation fails with a not-found message.
:::

## Usage Example

Register the dependencies, then call `AddContractsValidator()` once at startup:

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Extensions;
using RA.Utilities.Yarp.EfSqlite.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");
builder.Services.AddReverseProxy();
builder.Services.AddAuthorization();
builder.Services.AddCors();
builder.Services.AddRequestTimeouts();
builder.Services.AddRateLimiter(options => { });
builder.Services.AddOutputCache();

// highlight-next-line
builder.Services.AddContractsValidator();

var app = builder.Build();
```

Resolve a validator in an endpoint or service:

```csharp showLineNumbers
using FluentValidation;
using FluentValidation.Results;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

app.MapPost("/api/clusters", async (
    ClusterContract contract,
    IValidator<ClusterContract> validator,
    CancellationToken ct) =>
{
    ValidationResult result = await validator.ValidateAsync(contract, ct);

    return result.IsValid
        ? Results.Ok()
        : Results.ValidationProblem(result.ToDictionary());
});
```

To validate a standalone destination, header, or query parameter outside its parent contract, inject the corresponding interface, for example `IValidator<DestinationBaseContract>` or `IValidator<RouteHeaderBaseContract[]>`.

## Related

- [Extensions folder](./index.mdx) — namespace overview.
- [Package overview](../index.mdx) — features and getting started.
- [Validators](../Validators/index.mdx) — rules, nested validators, and validation flow.
- [`RA.Utilities.Yarp.UI.Services.Extensions`](../../RA.Utilities.Yarp.UI.Services/Extensions/ServiceCollectionExtensions.md) — `AddYarpUiServices()` calls `AddContractsValidator()`.
