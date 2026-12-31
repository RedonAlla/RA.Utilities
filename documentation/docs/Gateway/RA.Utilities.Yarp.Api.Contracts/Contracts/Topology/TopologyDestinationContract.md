---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Topology
```

# TopologyDestinationContract

A destination entry in the topology.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Name` | `string` | Yes | The name of this destination, unique within its cluster. |
| `Address` | `string` | Yes | Address of this destination, e.g. `https://127.0.0.1:123/abcd1234/`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Name`, `Address` | Required; payloads that omit them are rejected during serialization/deserialization. | `System.Text.Json` |
| All | No package validator; supplied by `ITopologyService.GetAsync`. | Not enforced |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Topology;

var destination = new TopologyDestinationContract
{
    Name = "primary",
    Address = "http://localhost:5001/",
};
```

## Related

- [`TopologyClusterContract`](./TopologyClusterContract.md) — cluster containing these entries.
- [`DestinationBaseContract`](../DestinationBaseContract.md) — full destination definition.
