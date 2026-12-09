---
sidebar_position: 11
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# HealthCheckBaseContract

Describes the health-check configuration of a cluster: which destinations stay available and how active and passive
probes behave.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `AvailableDestinationsPolicy` | `string` | No | Policy that decides which destinations may receive traffic. Defaults to `HealthyOrPanic`. |
| `Active` | `ActiveHealthCheckBaseContract?` | No | Out-of-band active probe settings. |
| `Passive` | `PassiveHealthCheckBaseContract?` | No | Live-traffic passive probe settings. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `AvailableDestinationsPolicy` | At most **200** characters (`HealthCheckConstrains.AvailableDestinationsPolicyMaxLength`) and must name a destinations policy registered with YARP, e.g. `NoOp`, `HealthyAndUnknown`, or `HealthyOrPanic`. `null` or empty falls back to the `HealthyOrPanic` default. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Active` | Follows [`ActiveHealthCheckBaseContract`](./ActiveHealthCheckBaseContract.md) rules. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Passive` | Follows [`PassiveHealthCheckBaseContract`](./PassiveHealthCheckBaseContract.md) rules. | `HealthCheckValidator`, `HealthCheckContractValidator` |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.
