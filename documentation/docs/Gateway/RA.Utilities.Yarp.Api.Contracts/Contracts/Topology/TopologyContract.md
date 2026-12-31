---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Topology
```

# TopologyContract

The route-to-cluster-to-destination topology of the proxy configuration. It contains only the identifiers and links
needed to render the configuration map.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Routes` | `TopologyRouteContract[]` | No | Every route, ordered by `RouteId`, with the `ClusterId` of the cluster it forwards to. Defaults to an empty array. |
| `Clusters` | `TopologyClusterContract[]` | No | Every cluster, ordered by `ClusterId`, with its destinations. Defaults to an empty array. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| All | No package validator; the contract is read-only output from `ITopologyService.GetAsync`. | Not enforced |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Topology;

var topology = new TopologyContract
{
    Routes = [new TopologyRouteContract { RouteId = "orders-api", ClusterId = "orders-cluster" }],
    Clusters =
    [
        new TopologyClusterContract
        {
            ClusterId = "orders-cluster",
            Destinations =
            [
                new TopologyDestinationContract { Name = "primary", Address = "http://localhost:5001/" },
            ],
        },
    ],
};
```

## Related

- [`TopologyRouteContract`](./TopologyRouteContract.md) — items of `Routes`.
- [`TopologyClusterContract`](./TopologyClusterContract.md) — items of `Clusters`.
- [`ITopologyService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Topology/ITopologyService.md) — returns this snapshot.
