---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IClusterService

Manages the cluster aggregate: its identifier, load balancing policy, destinations, metadata, and the one-to-one policy
blocks. Read operations return the **complete** cluster graph; write operations persist the supplied contract as a whole.

## Methods

| Method | Returns | Description |
|---|---|---|
| `ListAsync(ct)` | `Result<IReadOnlyList<ClusterContract>>` | Lists clusters ordered by `ClusterId`, each with its full configuration graph. |
| `GetAsync(clusterId, ct)` | `Result<ClusterContract>` | Gets one cluster with its full graph. |
| `CreateAsync(request, ct)` | `Result<string>` | Persists a new cluster and returns its `ClusterId`. |
| `ReplaceAsync(clusterId, request, ct)` | `Result` | Replaces the full cluster configuration; can also rename it. |
| `PatchAsync(clusterId, request, ct)` | `Result` | Renames the cluster and/or changes its load balancing policy. |
| `DeleteAsync(clusterId, ct)` | `Result` | Deletes the cluster. |

## Behavior

- **Full graph** — reads include destinations and their metadata, session affinity and cookie, health check with active
  and passive blocks, HTTP client with web proxy, forwarder request, and cluster metadata.
- **Empty results** — `ListAsync` returns a successful empty list when no clusters exist. It never returns `NotFound`.
- **Not found** — `Get`, `Replace`, `Patch`, and `Delete` return `NotFound` with `Cluster '<clusterId>' was not found.` when the cluster does not exist.
- **Create** — writes the whole graph in one `SaveChangesAsync` and returns `request.ClusterId`. The method does not
  pre-check for a duplicate ID; a duplicate surfaces as the database's unique-key `DbUpdateException`. Validate the
  contract first.
- **Rename conflicts** — `ReplaceAsync` and `PatchAsync` return `Conflict` when a new `ClusterId` already belongs to
  another cluster, for example `Cluster 'orders-v2' already exists.`
- **Patch scope** — only `ClusterId` and `LoadBalancingPolicy` change. An empty or whitespace policy falls back to YARP's
  `PowerOfTwoChoices` default. Destinations, metadata, and policy blocks are untouched.
- **Delete** — returns `NotFound` when no row was deleted. Dependent rows are removed according to the entity model's
  cascade behavior.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;
using Yarp.ReverseProxy.LoadBalancing;

Result<IReadOnlyList<ClusterContract>> list = await clusters.ListAsync(ct);

if (!list.Succeeded)
    return Results.Problem(list.Error!.Message);

var patch = new ClusterPatchContract
{
    ClusterId = "orders-cluster-v2",
    LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
};

Result renamed = await clusters.PatchAsync("orders-cluster", patch, ct);

return renamed.Succeeded
    ? Results.NoContent()
    : Results.Conflict(renamed.Error!.Message);
```

## Related

- [`IClusterMetadataService`](./IClusterMetadataService.md) — edit metadata without replacing the cluster.
- [`IDestinationService`](./IDestinationService.md) — manage destinations individually.
- [Clusters folder](./index.mdx) — all cluster interfaces.
