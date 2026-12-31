---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Cluster
```

# ClusterPatchContract

Partially updates a cluster: renames it when `ClusterId` differs from the current identifier and changes its
load-balancing policy.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `ClusterId` | `string` | Yes | New cluster identifier. Renames the cluster when it differs from the current ID. |
| `LoadBalancingPolicy` | `string?` | No | Load-balancing policy name. Falls back to `PowerOfTwoChoices` when omitted or blank. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `ClusterId` | Required; **3–200** characters (`ClusterConstants.MinLength` / `ClusterConstants.MaxLength`). | `ClusterPatchContractValidator` |
| `LoadBalancingPolicy` | When not null or whitespace: must match a registered `ILoadBalancingPolicy.Name` (case-insensitive); at most **200** characters (`ClusterConstants.LoadBalancingPolicyMaxLength`). Failure message: `{PropertyName} must be registered.` | `ClusterPatchContractValidator` |

The validator does not check whether the new identifier is already in use; `IClusterService.PatchAsync` returns a
`Conflict` result when renaming to an existing cluster ID.

`ClusterPatchContractValidator` is registered as `IValidator<ClusterPatchContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md) and requires
`IEnumerable<ILoadBalancingPolicy>` from DI.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Cluster;

var patch = new ClusterPatchContract
{
    ClusterId = "orders-cluster-v2",
    LoadBalancingPolicy = "RoundRobin",
};
```

## Related

- [`ClusterContract`](./ClusterContract.md) — full cluster definition used by create and replace operations.
- [`IClusterService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/IClusterService.md) — consumes the patch contract in `PatchAsync`.
- [Cluster validators](../../Validators/Cluster/index.mdx) — rule reference.
