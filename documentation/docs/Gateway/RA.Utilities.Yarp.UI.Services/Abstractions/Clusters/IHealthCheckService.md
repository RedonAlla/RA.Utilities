---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IHealthCheckService

Manages the optional health check block of a cluster, including its active and passive probes. The block is
**one-to-one** with the cluster: it may exist at most once, so it is created once and replaced afterwards.

## Methods

| Method | Returns | Description |
|---|---|---|
| `CreateAsync(clusterId, request, ct)` | `Result<HealthCheckBaseContract>` | Creates the cluster's health check block and returns it. |
| `GetAsync(clusterId, ct)` | `Result<HealthCheckBaseContract>` | Gets the health check block, including active and passive settings. |
| `ReplaceAsync(clusterId, request, ct)` | `Result` | Replaces the existing health check block. |
| `DeleteAsync(clusterId, ct)` | `Result` | Deletes the health check block. |

## Behavior

- **Create** — returns `NotFound` when the cluster is missing and `Conflict` with
  `Cluster '<clusterId>' already has a health check.` when the block already exists. On success the stored contract is
  returned.
- **Get** — returns `NotFound` when the cluster or the block is missing. The result includes `AvailableDestinationsPolicy`,
  `Active`, and `Passive`.
- **Replace** — returns `NotFound` when the block does not exist; use `CreateAsync` for the first write.
- **Delete** — returns `NotFound` when the cluster or the block is absent.
- **Defaults** — YARP defaults are preserved by the contract when properties are omitted; validation is handled by the
  registered `HealthCheckContractValidator`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

Result<HealthCheckBaseContract> current = await healthChecks.GetAsync("orders-cluster", ct);

if (!current.Succeeded)
{
    var request = new HealthCheckBaseContract
    {
        Passive = new PassiveHealthCheckBaseContract { Enabled = true },
    };

    Result<HealthCheckBaseContract> created =
        await healthChecks.CreateAsync("orders-cluster", request, ct);

    return created.Succeeded
        ? Results.Created("/api/clusters/orders-cluster/health-check", created.Value)
        : Results.Conflict(created.Error!.Message);
}

return Results.Ok(current.Value);
```

## Related

- [`IClusterService`](./IClusterService.md) — health checks are also replaced as part of the cluster graph.
- [`RA.Utilities.Yarp.Api.Contracts`](../../../RA.Utilities.Yarp.Api.Contracts/index.mdx) — full contract and validation
  rules.
- [Clusters folder](./index.mdx) — all cluster interfaces.
