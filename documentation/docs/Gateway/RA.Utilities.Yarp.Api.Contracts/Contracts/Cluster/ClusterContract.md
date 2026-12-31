---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Cluster
```

# ClusterContract

Describes a cluster: the group of equivalent destinations and the policies YARP applies when forwarding requests to
them.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `ClusterId` | `string?` | No | Globally unique identifier of the cluster. Required by `ClusterContractValidator`; typically supplied by the API route or payload. |
| `LoadBalancingPolicy` | `string?` | No | Load-balancing policy name. Defaults to `PowerOfTwoChoices` (`LoadBalancingPolicies.PowerOfTwoChoices`). |
| `SessionAffinity` | `SessionAffinityBaseContract?` | No | Sticky-routing configuration for the cluster. |
| `HealthCheck` | `HealthCheckBaseContract?` | No | Active and passive health-check configuration. |
| `HttpClient` | `HttpClientBaseContract?` | No | HTTP client settings used to call the cluster's destinations. |
| `HttpRequest` | `ForwarderRequestBaseContract?` | No | Settings for outgoing requests forwarded to destinations. |
| `Destinations` | `DestinationBaseContract[]?` | No | Destinations associated with the cluster. Destination names must be unique within the cluster. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe the cluster. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `ClusterId` | Required; **3–200** characters (`ClusterConstants.MinLength` / `ClusterConstants.MaxLength`); must not already exist in `IYarpDataStore.Clusters` (case-sensitive). Asynchronous — run with `ValidateAsync`. | `ClusterContractValidator` |
| `LoadBalancingPolicy` | When not null or whitespace: must match a registered `ILoadBalancingPolicy.Name` (case-insensitive); at most **200** characters (`ClusterConstants.LoadBalancingPolicyMaxLength`). Failure message: `{PropertyName} must be registered.` | `ClusterContractValidator` |
| `Destinations` | Each entry follows [`DestinationBaseContract`](../DestinationBaseContract.md) rules, and destination names must be unique within the cluster (case-sensitive). Failures use paths such as `Destinations[0].Address`. | `DestinationValidator` nested in `ClusterContractValidator` |
| `SessionAffinity` | When set, follows [`SessionAffinityBaseContract`](../SessionAffinityBaseContract.md) rules with the cluster ID in messages. | `SessionAffinityValidator` nested in `ClusterContractValidator` |
| `HealthCheck` | When set, follows [`HealthCheckBaseContract`](../HealthCheckBaseContract.md) rules with the cluster ID in messages. | `HealthCheckValidator` nested in `ClusterContractValidator` |
| `HttpClient` | When set, follows [`HttpClientBaseContract`](../HttpClientBaseContract.md) rules with the cluster ID in messages. | `HttpClientValidator<HttpClientBaseContract>` nested in `ClusterContractValidator` |
| `HttpRequest` | When set, follows [`ForwarderRequestBaseContract`](../ForwarderRequestBaseContract.md) rules. | `ForwarderContractValidator<ForwarderRequestBaseContract>` nested in `ClusterContractValidator` |
| `Metadata` | When set: keys must not be empty or whitespace and values must not be `null`. Key uniqueness is not checked here. | `ClusterContractValidator` via `MustBeValidMetadata` |

`ClusterContractValidator` is registered as `IValidator<ClusterContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md). Its constructor requires
`IEnumerable<IAvailableDestinationsPolicy>`, `IEnumerable<ILoadBalancingPolicy>`, `IEnumerable<IAffinityFailurePolicy>`,
`IEnumerable<IActiveHealthCheckPolicy>`, `IEnumerable<IPassiveHealthCheckPolicy>`, and `IYarpDataStore`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

var cluster = new ClusterContract
{
    ClusterId = "orders-cluster",
    LoadBalancingPolicy = "PowerOfTwoChoices",
    Destinations =
    [
        new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.internal/",
        },
    ],
    HealthCheck = new HealthCheckBaseContract(),
    Metadata = new Dictionary<string, string> { ["team"] = "orders" },
};
```

## Related

- [`ClusterPatchContract`](./ClusterPatchContract.md) — partial update payload for a cluster.
- [`IClusterService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/IClusterService.md) — UI service that creates, replaces, and patches clusters.
- [Cluster validators](../../Validators/Cluster/index.mdx) — rule reference and nested validation flow.
