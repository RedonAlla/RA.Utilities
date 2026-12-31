---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Cluster
```

# ClusterMetadataContract

Describes the value of a single cluster metadata entry. The entry's key is supplied separately by the API route that
identifies the entry, so this contract carries only the value.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Value` | `string` | Yes | The metadata value. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Value` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Value` | No package-level length limit. | Not enforced |

No package validator covers `ClusterMetadataContract`; the contract relies on `System.Text.Json` for the required
member. Metadata key/value rules on the aggregate `ClusterContract.Metadata` dictionary are enforced by
`ClusterContractValidator`, but this standalone update payload has no FluentValidation validator.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;

var metadata = new ClusterMetadataContract
{
    Value = "orders",
};
```

## Related

- [`ClusterContract`](./ClusterContract.md) — cluster metadata dictionaries on the aggregate payload.
- [`IClusterMetadataService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/IClusterMetadataService.md) — consumes this contract in `UpdateAsync`.
