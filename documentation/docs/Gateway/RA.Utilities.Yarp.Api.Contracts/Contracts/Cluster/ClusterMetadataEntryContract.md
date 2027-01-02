---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Cluster
```

# ClusterMetadataEntryContract

Describes a single cluster metadata entry, including its key. Entries are sent inside
[`ClusterMetadataMergeContract.Entries`](./ClusterMetadataMergeContract.md).

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Key` | `string` | Yes | The metadata key. Must not be empty or whitespace. |
| `Value` | `string` | Yes | The metadata value. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Key`, `Value` | Required; payloads that omit them are rejected. | `System.Text.Json` |
| `Key` | Must not be empty or whitespace (`Metadata keys must not be empty or whitespace.`). | `ClusterMetadataEntryContractValidator` |
| `Value` | Must not be `null` (`Metadata value for key '{Key}' must not be null.`); an empty string is allowed. | `ClusterMetadataEntryContractValidator` |
| `Key` (collection) | When entries are sent inside `ClusterMetadataMergeContract`, keys must be unique, compared case-sensitively. | `ClusterMetadataMergeContractValidator` |

`ClusterMetadataEntryContractValidator` is registered as `IValidator<ClusterMetadataEntryContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md), and runs nested inside
`ClusterMetadataMergeContractValidator`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;

var entry = new ClusterMetadataEntryContract
{
    Key = "team",
    Value = "checkout",
};
```

## Related

- [`ClusterMetadataMergeContract`](./ClusterMetadataMergeContract.md) — merge payload that carries the entries.
- [`ClusterMetadataContract`](./ClusterMetadataContract.md) — value payload for updating one existing entry.
- [Cluster validators](../../Validators/Cluster/index.mdx) — rule reference.
