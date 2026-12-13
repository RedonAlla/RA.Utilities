---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IDestinationMetadataService

Manages individual metadata entries of a cluster destination. It supports entry-level updates and deletes only; there is
no get/merge/replace-all surface.

## Methods

| Method | Returns | Description |
|---|---|---|
| `UpdateAsync(clusterId, destinationName, key, request, ct)` | `Result` | Updates the value of an existing metadata entry. |
| `DeleteAsync(clusterId, destinationName, key, ct)` | `Result` | Deletes a single metadata entry. |

## Behavior

- **Entry must exist** — `UpdateAsync` returns `NotFound` when the destination or the key does not exist; it does not
  create the entry. New entries are added through `IDestinationService.CreateAsync`/`ReplaceAsync` with a metadata
  dictionary, or through the cluster graph.
- **Delete** — returns `NotFound` when the destination or key is missing.
- **Lookup** — the destination is located by `clusterId` + `destinationName`. Names and metadata keys are compared with
  ordinal (case-sensitive) equality.
- **Reading** — there is no list/get method here. Fetch the destination with
  [`IDestinationService.GetAsync`](./IDestinationService.md) and read `DestinationBaseContract.Metadata`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

Result updated = await metadata.UpdateAsync(
    "orders-cluster",
    "orders-a",
    "zone",
    new DestinationMetadataContract { Value = "eu-west-1b" },
    ct);

if (!updated.Succeeded)
    return Results.NotFound();

// Read all entries through the destination itself.
Result<DestinationBaseContract> destination =
    await destinations.GetAsync("orders-cluster", "orders-a", ct);

Dictionary<string, string>? entries = destination.Succeeded ? destination.Value.Metadata : null;
```

## Related

- [`IDestinationService`](./IDestinationService.md) — create, read, and replace destinations with their metadata.
- [Clusters folder](./index.mdx) — all cluster interfaces.
