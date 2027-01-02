---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Routes
```

# IRouteMetadataService

Manages the arbitrary key-value metadata entries of a route. Keys are compared with ordinal (case-sensitive) equality.

## Methods

| Method | Returns | Description |
|---|---|---|
| `GetAsync(routeId, ct)` | `Result<Dictionary<string, string>>` | Gets every metadata entry of the route. |
| `MergeAsync(routeId, metadata, ct)` | `Result<Dictionary<string, string>>` | Adds or updates the supplied entries and keeps the rest; returns the merged set. |
| `ReplaceAsync(routeId, metadata, ct)` | `Result` | Replaces every metadata entry with the supplied set. |
| `UpdateAsync(routeId, key, request, ct)` | `Result` | Updates the value of an existing entry. |
| `DeleteAllAsync(routeId, ct)` | `Result` | Deletes every metadata entry. |
| `DeleteAsync(routeId, key, ct)` | `Result` | Deletes a single entry. |

## Behavior

- **Get and Replace require existing metadata** — both return `NotFound` when the route has no metadata at all, not just
  when the route is missing. Seed the first entries with `MergeAsync`.
- **Merge is the upsert** — entries are added when the key is new and updated when it exists; keys absent from the
  request stay. It returns the complete metadata set after the merge. The request is a `RouteMetadataMergeContract`
  and is validated automatically: duplicate keys (compared case-sensitively) return a `Validation` error with
  `Errors["Entries"] = ["Metadata keys must be unique (case-sensitive)."]`, and blank keys or `null` values return
  field-level errors such as `Entries[0].Key`.
- **Update does not create** — `UpdateAsync` returns `NotFound` when the key does not exist.
- **Delete semantics** — `DeleteAsync` returns `NotFound` when the key is missing; `DeleteAllAsync` returns `NotFound`
  when there is nothing to delete.
- **Missing route** — every method returns `NotFound` when the route itself does not exist.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

Result<Dictionary<string, string>> merged = await metadata.MergeAsync(
    "orders-api",
    new RouteMetadataMergeContract
    {
        Entries =
        [
            new RouteMetadataEntryContract { Key = "owner", Value = "checkout" },
            new RouteMetadataEntryContract { Key = "tier", Value = "gold" },
        ],
    },
    ct);

if (!merged.Succeeded)
    return Results.Problem(merged.Error!.Message);

Result updated = await metadata.UpdateAsync(
    "orders-api",
    "tier",
    new RouteMetadataContract { Value = "platinum" },
    ct);
```

## Related

- [`IRouteService`](./IRouteService.md) — read or replace metadata as part of the full route graph.
- [`IClusterMetadataService`](../Clusters/IClusterMetadataService.md) — the same model for clusters.
- [Routes folder](./index.mdx) — all route interfaces.
