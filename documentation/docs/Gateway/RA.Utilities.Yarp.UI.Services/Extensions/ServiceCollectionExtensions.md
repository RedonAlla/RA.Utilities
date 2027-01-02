---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services
```

# ServiceCollectionExtensions

Registers the YARP UI services with the dependency injection container.

## Methods

| Method | Returns | Description |
|---|---|---|
| `AddYarpUiServices()` | `IServiceCollection` | Registers the contract validators and all 15 UI services as scoped services, then returns the collection for chaining. |

## Behavior

Calling `AddYarpUiServices()`:

1. Calls `AddContractsValidator()` from
   [`RA.Utilities.Yarp.Api.Contracts.Extensions`](../../RA.Utilities.Yarp.Api.Contracts/Extensions/ServiceCollectionExtensions.md),
   registering the `IValidator<T>` implementations for `ClusterContract`, `ClusterPatchContract`,
   `ClusterMetadataEntryContract`, `ClusterMetadataMergeContract`, `RouteContract`,
   `RouteMetadataEntryContract`, `RouteMetadataMergeContract`, the route
   transform/header/query parameter contracts, `DestinationBaseContract`, `SessionAffinityBaseContract`,
   `HealthCheckBaseContract`, `HttpClientBaseContract`, and `ForwarderRequestBaseContract`.
2. Registers each service as **scoped**, so it shares the request's `IYarpDataStore` and EF Core change tracker.
3. Returns the same `IServiceCollection` for chaining.

| Service | Implementation (internal) | Lifetime |
|---|---|---|
| `IClusterService` | `ClusterService` | Scoped |
| `IClusterMetadataService` | `ClusterMetadataService` | Scoped |
| `IDestinationService` | `DestinationService` | Scoped |
| `IDestinationMetadataService` | `DestinationMetadataService` | Scoped |
| `IHealthCheckService` | `HealthCheckService` | Scoped |
| `IHttpClientConfigService` | `HttpClientConfigService` | Scoped |
| `IHttpRequestConfigService` | `HttpRequestConfigService` | Scoped |
| `ISessionAffinityService` | `SessionAffinityService` | Scoped |
| `IConfigurationTransferService` | `ConfigurationTransferService` | Scoped |
| `ITopologyService` | `TopologyService` | Scoped |
| `IRouteService` | `RouteService` | Scoped |
| `IRouteMatchHeaderService` | `RouteMatchHeaderService` | Scoped |
| `IRouteMatchQueryParameterService` | `RouteMatchQueryParameterService` | Scoped |
| `IRouteMetadataService` | `RouteMetadataService` | Scoped |
| `IRouteTransformService` | `RouteTransformService` | Scoped |

## Requirements

`AddYarpUiServices()` does **not** register its dependencies. Before resolving a service:

| Requirement | Registered by | Used by |
|---|---|---|
| `IYarpDataStore` | Your application, e.g. `AddYarpSqliteDbContext(...)` | All services. |
| `IOptions<JsonOptions>` | ASP.NET Core hosts automatically; call `AddOptions()` in other hosts | `IConfigurationTransferService` only. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.EfSqlite.Extensions;
using RA.Utilities.Yarp.UI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");

// highlight-next-line
builder.Services.AddYarpUiServices();

var app = builder.Build();

app.Services.EnsureProxyConfigDatabaseCreated();
```

Inject a service in an endpoint or component:

```csharp showLineNumbers
app.MapGet("/api/topology", async (ITopologyService topology, CancellationToken ct) =>
{
    Result<TopologyContract> result = await topology.GetAsync(ct);
    return result.Succeeded ? Results.Ok(result.Value) : Results.Problem();
});
```

:::tip
Register once at startup. The extension does not guard against repeated calls; each call adds another set of scoped
descriptors, and the last registration wins for single-service resolution.
:::

## Related

- [Package overview](../index.mdx) — getting started and failure handling.
- [Abstractions](../Abstractions/index.mdx) — every interface registered here.
- [`RA.Utilities.Yarp.Api.Contracts.Extensions`](../../RA.Utilities.Yarp.Api.Contracts/Extensions/ServiceCollectionExtensions.md)
  — the validator registration the extension calls.
