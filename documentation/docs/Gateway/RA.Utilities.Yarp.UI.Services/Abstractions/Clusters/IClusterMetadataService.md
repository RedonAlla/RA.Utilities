---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IClusterMetadataService

Manages the arbitrary key-value metadata entries of a cluster. Keys are compared with ordinal (case-sensitive) equality.

## Methods

| Method | Returns | Description |
|---|---|---|
| `GetAsync(clusterId, ct)` | `Result<Dictionary<string, string>>` | Gets every metadata entry of the cluster. |
| `MergeAsync(clusterId, request, ct)` | `Result<Dictionary<string, string>>` | Adds or updates the supplied entries and keeps the rest; returns the merged set. |
| `ReplaceAsync(clusterId, metadata, ct)` | `Result` | Replaces every metadata entry with the supplied set. |
| `UpdateAsync(clusterId, key, request, ct)` | `Result` | Updates the value of an existing entry. |
| `DeleteAllAsync(clusterId, ct)` | `Result` | Deletes every metadata entry. |
| `DeleteAsync(clusterId, key, ct)` | `Result` | Deletes a single entry. |

## Behavior

- **Get and Replace require existing metadata** — both return `NotFound` when the cluster has no metadata at all, not
  just when the cluster is missing. Seed the first entries with `MergeAsync`.
- **Merge is the upsert** — request entries are added when the key is new and updated when it exists; keys absent from
  the request stay. It returns the complete metadata set after the merge. The request is a
  `ClusterMetadataMergeContract` and is validated automatically: duplicate keys (compared case-sensitively) return a
  `Validation` error with `Errors["Entries"] = ["Metadata keys must be unique (case-sensitive)."]`, and blank keys or
  `null` values return field-level errors such as `Entries[0].Key`.
- **Update does not create** — `UpdateAsync` returns `NotFound` when the key does not exist. Use `MergeAsync` to insert.
- **Delete semantics** — `DeleteAsync` returns `NotFound` when the key is missing; `DeleteAllAsync` returns `NotFound`
  when there is nothing to delete.
- **Missing cluster** — every method returns `NotFound` when the cluster itself does not exist.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

Result<Dictionary<string, string>> merged = await metadata.MergeAsync(
    "orders-cluster",
    new ClusterMetadataMergeContract
    {
        Entries =
        [
            new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
            new ClusterMetadataEntryContract { Key = "tier", Value = "gold" },
        ],
    },
    ct);

if (!merged.Succeeded)
    return Results.Problem(merged.Error!.Message);

Result updated = await metadata.UpdateAsync(
    "orders-cluster",
    "tier",
    new ClusterMetadataContract { Value = "platinum" },
    ct);
```

## Related

- [`IClusterService`](./IClusterService.md) — read or replace metadata as part of the full cluster graph.
- [`IRouteMetadataService`](../Routes/IRouteMetadataService.md) — the same model for routes.
- [Clusters folder](./index.mdx) — all cluster interfaces.
