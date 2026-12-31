---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Definitions
```

# IConfigurationTransferService

Imports and exports gateway configuration in the standard
[YARP JSON configuration file format](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/config-files).

## Methods

| Method | Returns | Description |
|---|---|---|
| `ExportAsync(ct)` | `Result<byte[]>` | Serializes all routes and clusters to UTF-8 JSON. |
| `ImportAsync(stream, ct)` | `Result<ImportResultContract>` | Validates and imports routes and clusters from a JSON stream. |

## Export

- Loads every cluster (destinations with metadata, session affinity, health checks, HTTP client, forwarder request,
  cluster metadata) and every route (match, metadata, transforms), ordered by ID.
- Resolves each route's `ClusterId` to the cluster's string identifier.
- Produces the `ReverseProxy` shape:

```json showLineNumbers
{
  "ReverseProxy": {
    "Routes": {
      "orders-api": {
        "ClusterId": "orders-cluster",
        "Match": { "Path": "/api/orders/{**catch-all}" }
      }
    },
    "Clusters": {
      "orders-cluster": {
        "Destinations": {
          "orders-a": { "Address": "https://orders-a.internal/" }
        }
      }
    }
  }
}
```

- Serialization uses `Microsoft.AspNetCore.Http.Json.JsonOptions.SerializerOptions` from DI. Web hosts register it
  automatically; other hosts must call `AddOptions()`. See
  [Troubleshooting](../../troubleshooting.mdx#invalidoperationexception-no-service-for-type-ioptionsjsonoptions-has-been-registered).

## Import

`ImportAsync` is **all-or-nothing**. It returns the first applicable error and never saves a partial configuration:

1. **Empty input** — a seekable, empty stream returns `Validation` with
   `Errors["file"] = ["A non-empty JSON configuration file is required."]`.
2. **Malformed JSON** — parse failures return `Invalid` with
   `The file is not a valid JSON configuration: <reason>`.
3. **Missing section** — a document without `ReverseProxy` returns `Validation` with
   `Errors["ReverseProxy"] = ["The file must contain a 'ReverseProxy' section."]`.
4. **No definitions** — a file with no routes and no clusters returns `Validation` for the `ReverseProxy` section.
5. **Null entries** — a `null` value under `Routes`, `Clusters`, or a cluster's `Destinations` returns `Validation`
   with `Errors["Routes['<routeId>']"]`, `Errors["Clusters['<clusterId>']"]`, or
   `Errors["Clusters['<clusterId>'].Destinations['<destinationName>']"]`, carrying `The route definition must not be null.`,
   `The cluster definition must not be null.`, or `The destination definition must not be null.` Null-entry errors are
   reported together with contract-validation errors.
6. **Contract validation** — every cluster is validated with `IValidator<ClusterContract>` and every route with
   `IValidator<RouteContract>`. Messages are keyed by path, e.g. `Clusters['orders-cluster'].Destinations[0].Address` or
   `Routes['orders-api'].Match.Path`.
7. **Existing definitions** — if any cluster or route ID in the file already exists, the import returns `Conflict`
   listing the conflicting clusters and routes; nothing is imported.
8. **Cluster references** — a route's `ClusterId` is resolved first against clusters in the same file, then against
   stored clusters. An unknown id returns `Validation` under `Routes['<routeId>'].ClusterId`.
9. **Single save** — all clusters and routes are added and persisted in one `SaveChangesAsync`. The result lists the
   imported cluster and route IDs.

Dictionary keys in `ReverseProxy.Routes` and `ReverseProxy.Clusters` become the `RouteId` and `ClusterId`; they are not
part of the entry payload.

:::note
All route `ClusterId` references are resolved before any cluster or route is added to the data store. A failed import
therefore neither saves changes nor leaves entities tracked, so the same scoped `IYarpDataStore` can be reused after a
validation error.
:::

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Definitions;

// Export
Result<byte[]> exported = await transfer.ExportAsync(ct);

if (!exported.Succeeded)
    return Results.Problem(exported.Error!.Message);

await File.WriteAllBytesAsync("yarp-config.json", exported.Value, ct);

// Import
await using Stream stream = File.OpenRead("yarp-config.json");
Result<ImportResultContract> imported = await transfer.ImportAsync(stream, ct);

if (!imported.Succeeded)
{
    Error error = imported.Error!;

    return error.Kind switch
    {
        ErrorKind.Conflict => Results.Conflict(error.Message),
        ErrorKind.Validation => Results.ValidationProblem(
            error.Errors!.ToDictionary(p => p.Key, p => p.Value)),
        _ => Results.BadRequest(error.Message),
    };
}

return Results.Ok(imported.Value);
```

:::warning
The stream must be readable, non-empty, and positioned at its start. A reused `MemoryStream` left at the end fails JSON
parsing.
:::

## Related

- [`RA.Utilities.Yarp.Api.Contracts.Definitions`](../../../RA.Utilities.Yarp.Api.Contracts/Contracts/Definitions/index.mdx) —
  the import/export contracts and the validation applied on import.
- [Cluster validators](../../../RA.Utilities.Yarp.Api.Contracts/Validators/Cluster/index.mdx) and
  [Route validators](../../../RA.Utilities.Yarp.Api.Contracts/Validators/Route/index.mdx) — rules applied to imported definitions.
- [Troubleshooting & FAQ](../../troubleshooting.mdx) — import conflicts, validation paths, and JSON options.
- [Definitions folder](./index.mdx) — all definition interfaces.
