---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Topology
```

# TopologyClusterContract

A cluster entry in the topology with its destinations.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `ClusterId` | `string?` | No | The globally unique identifier of the cluster. |
| `Destinations` | `TopologyDestinationContract[]` | No | The destinations associated with this cluster, ordered by `Name`. Defaults to an empty array. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| All | No package validator; supplied by `ITopologyService.GetAsync` with clusters ordered by `ClusterId`. | Not enforced |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Topology;

var cluster = new TopologyClusterContract
{
    ClusterId = "orders-cluster",
    Destinations =
    [
        new TopologyDestinationContract { Name = "primary", Address = "http://localhost:5001/" },
    ],
};
```

## Related

- [`TopologyContract`](./TopologyContract.md) — root snapshot containing these entries.
- [`TopologyDestinationContract`](./TopologyDestinationContract.md) — items of `Destinations`.
- [`ClusterContract`](../Cluster/ClusterContract.md) — full cluster definition behind the identifier.
