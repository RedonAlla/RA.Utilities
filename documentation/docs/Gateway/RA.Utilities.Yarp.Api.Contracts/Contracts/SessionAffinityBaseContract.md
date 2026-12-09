---
sidebar_position: 9
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# SessionAffinityBaseContract

Describes the sticky-routing options of a cluster, keeping a client on the same destination for the duration of an
affinity key.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Enabled` | `bool?` | No | Whether session affinity is enabled. |
| `Policy` | `string?` | No | Affinity policy name, e.g. `Cookie` or `CustomHeader`. |
| `FailurePolicy` | `string?` | No | Strategy for an affinitized request whose destination is missing, e.g. `Assigned` or `Redistribute`. |
| `AffinityKeyName` | `string` | Yes | Name of the cookie or header that stores the affinity key. Must be unique across clusters. |
| `Cookie` | `SessionAffinityCookieBaseContract?` | No | Cookie settings used when `Policy` is `Cookie`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Policy` | At most **200** characters (`SessionAffinityConstrain.PolicyMaxLength`). | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `Policy` | Must name a session affinity policy registered with YARP. | YARP at runtime |
| `FailurePolicy` | At most **200** characters (`SessionAffinityConstrain.FailurePolicyMaxLength`) and must name a registered failure policy; `null` or empty falls back to the `Redistribute` default. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `AffinityKeyName` | Required and must be **1–200** characters (`SessionAffinityConstrain.AffinityKeyNameMinLength` / `SessionAffinityConstrain.AffinityKeyNameMaxLength`). | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `AffinityKeyName` | Must be unique across clusters, otherwise affinitized requests can be misrouted. | Not enforced |
| `Cookie` | Only meaningful when `Policy` is `Cookie`; follows [`SessionAffinityCookieBaseContract`](./SessionAffinityCookieBaseContract.md) rules. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.
