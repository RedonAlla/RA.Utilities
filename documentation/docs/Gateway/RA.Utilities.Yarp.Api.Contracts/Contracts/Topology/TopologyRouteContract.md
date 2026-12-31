---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Topology
```

# TopologyRouteContract

A route entry in the topology, linking the route to the cluster it forwards to.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `RouteId` | `string?` | No | Globally unique identifier of the route. |
| `ClusterId` | `string?` | No | The `ClusterId` of the cluster that requests matching this route are proxied to. `null` when the route is not assigned to any cluster. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| All | No package validator; supplied by `ITopologyService.GetAsync` with routes ordered by `RouteId`. | Not enforced |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Topology;

var route = new TopologyRouteContract
{
    RouteId = "orders-api",
    ClusterId = "orders-cluster",
};
```

## Related

- [`TopologyContract`](./TopologyContract.md) — root snapshot containing these entries.
- [`RouteContract`](../Route/RouteContract.md) — full route definition behind the identifier.
