---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Topology
```

# ITopologyService

Returns a read-only snapshot of the gateway topology: every route with the cluster it forwards to, and every cluster
with its destinations.

## Methods

| Method | Returns | Description |
|---|---|---|
| `GetAsync(ct)` | `Result<TopologyContract>` | Gets the current route/cluster/destination topology. |

## Behavior

- **Routes** — `TopologyContract.Routes` is ordered by `RouteId`; each entry carries `RouteId` and the `ClusterId` it
  forwards to. `ClusterId` is `null` when the route is not assigned to a cluster.
- **Clusters** — `TopologyContract.Clusters` is ordered by `ClusterId`; each entry lists its destinations ordered by
  `Name`, with each destination's `Name` and `Address`.
- **Empty state** — an empty store returns a successful result with empty `Routes` and `Clusters` arrays. `GetAsync`
  does not return `NotFound`.
- **Read-only** — the service never writes and tracks no entities; use the cluster and route services for changes.
- **Scope** — only identifiers and endpoints are returned. Metadata, policies, and match criteria are omitted to keep the
  payload small.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Topology;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Topology;

Result<TopologyContract> result = await topology.GetAsync(ct);

if (!result.Succeeded)
    return Results.Problem(result.Error!.Message);

foreach (TopologyRouteContract route in result.Value.Routes)
    Console.WriteLine($"{route.RouteId} -> {route.ClusterId ?? "(no cluster)"}");

foreach (TopologyClusterContract cluster in result.Value.Clusters)
    Console.WriteLine($"{cluster.ClusterId}: {cluster.Destinations.Length} destination(s)");
```

## Related

- [`RA.Utilities.Yarp.Api.Contracts.Topology`](../../../RA.Utilities.Yarp.Api.Contracts/Contracts/Topology/index.mdx) — the returned
  contracts.
- [Topology folder](./index.mdx) — the topology abstraction.
- [Package overview](../../index.mdx) — getting started and failure handling.
