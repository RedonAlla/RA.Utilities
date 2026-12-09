---
sidebar_position: 13
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# PassiveHealthCheckBaseContract

Describes the passive health checks that observe live traffic and reactivate destinations after a period.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Enabled` | `bool?` | No | Whether passive health checks are enabled. |
| `Policy` | `string?` | No | Passive health check policy name, e.g. `TransportFailureRate`. |
| `ReactivationPeriod` | `TimeSpan?` | No | Period after which an unhealthy destination reverts to `DestinationHealth.Unknown`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Policy` | At most **200** characters (`PassiveHealthCheckConstants.PolicyMaxLength`) and, when set, must name a passive policy registered with YARP, e.g. `TransportFailureRate`. `null` or empty falls back to the `TransportFailureRate` default. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `ReactivationPeriod` | Optional; when set, must be a positive duration. | `HealthCheckValidator`, `HealthCheckContractValidator` |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.
