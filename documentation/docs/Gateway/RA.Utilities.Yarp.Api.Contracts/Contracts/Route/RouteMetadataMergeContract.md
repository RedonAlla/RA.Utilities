---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteMetadataMergeContract

Describes the metadata entries to add to or update on a route. It is the request payload of
`IRouteMetadataService.MergeAsync`: entries with new keys are added, entries with existing keys are updated, and
metadata entries that are not part of the request stay unchanged.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Entries` | `RouteMetadataEntryContract[]` | Yes | The metadata entries to add or update. Each key may appear at most once. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Entries` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Entries` | Must not be `null` (`Metadata entries are required.`). | `RouteMetadataMergeContractValidator` |
| `Entries` | Keys must be unique, compared case-sensitively (`StringComparer.Ordinal`). Failure message: `Metadata keys must be unique (case-sensitive).` | `RouteMetadataMergeContractValidator` |
| `Entries[i]` | Each entry is validated by `RouteMetadataEntryContractValidator`; failures use paths such as `Entries[0].Key`. | `RouteMetadataMergeContractValidator` |

`RouteMetadataMergeContractValidator` is registered as `IValidator<RouteMetadataMergeContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md). `IRouteMetadataService.MergeAsync`
runs this validator automatically and returns a `Validation` error when it fails.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;

var merge = new RouteMetadataMergeContract
{
    Entries =
    [
        new RouteMetadataEntryContract { Key = "team", Value = "checkout" },
        new RouteMetadataEntryContract { Key = "tier", Value = "gold" },
    ],
};
```

## Related

- [`RouteMetadataEntryContract`](./RouteMetadataEntryContract.md) — a single entry in the collection.
- [`RouteMetadataContract`](./RouteMetadataContract.md) — value payload for updating one existing entry.
- [`IRouteMetadataService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Routes/IRouteMetadataService.md) — consumes this contract in `MergeAsync`.
- [Route validators](../../Validators/Route/index.mdx) — rule reference.
