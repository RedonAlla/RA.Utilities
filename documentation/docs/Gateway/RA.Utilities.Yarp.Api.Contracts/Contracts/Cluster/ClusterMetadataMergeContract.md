---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Cluster
```

# ClusterMetadataMergeContract

Describes the metadata entries to add to or update on a cluster. It is the request payload of
`IClusterMetadataService.MergeAsync`: entries with new keys are added, entries with existing keys are updated, and
metadata entries that are not part of the request stay unchanged.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Entries` | `ClusterMetadataEntryContract[]` | Yes | The metadata entries to add or update. Each key may appear at most once. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Entries` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Entries` | Must not be `null` (`Metadata entries are required.`). | `ClusterMetadataMergeContractValidator` |
| `Entries` | Keys must be unique, compared case-sensitively (`StringComparer.Ordinal`). Failure message: `Metadata keys must be unique (case-sensitive).` | `ClusterMetadataMergeContractValidator` |
| `Entries[i]` | Each entry is validated by `ClusterMetadataEntryContractValidator`; failures use paths such as `Entries[0].Key`. | `ClusterMetadataMergeContractValidator` |

`ClusterMetadataMergeContractValidator` is registered as `IValidator<ClusterMetadataMergeContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md). `IClusterMetadataService.MergeAsync`
runs this validator automatically and returns a `Validation` error when it fails.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;

var merge = new ClusterMetadataMergeContract
{
    Entries =
    [
        new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
        new ClusterMetadataEntryContract { Key = "tier", Value = "gold" },
    ],
};
```

## Related

- [`ClusterMetadataEntryContract`](./ClusterMetadataEntryContract.md) — a single entry in the collection.
- [`ClusterMetadataContract`](./ClusterMetadataContract.md) — value payload for updating one existing entry.
- [`IClusterMetadataService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/IClusterMetadataService.md) — consumes this contract in `MergeAsync`.
- [Cluster validators](../../Validators/Cluster/index.mdx) — rule reference.
