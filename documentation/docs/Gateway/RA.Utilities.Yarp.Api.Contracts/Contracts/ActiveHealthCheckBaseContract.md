---
sidebar_position: 12
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# ActiveHealthCheckBaseContract

Describes the out-of-band health probes YARP sends to destinations, independent of live traffic.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Enabled` | `bool?` | No | Whether active health checks are enabled. |
| `Interval` | `TimeSpan?` | No | How often destinations are probed. |
| `Timeout` | `TimeSpan?` | No | Probe timeout, after which a destination is considered unhealthy. |
| `Policy` | `string` | No | Active health check policy. Defaults to `ConsecutiveFailures`. |
| `Path` | `string?` | No | HTTP endpoint path used for the probe. |
| `Query` | `string?` | No | Query string appended to the probe, including the leading `?`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Policy` | At most **200** characters (`ActiveHealthCheckConstrains.PolicyMaxLength`) and must name an active policy registered with YARP, e.g. `ConsecutiveFailures`. `null` or empty falls back to the default policy when the registration check runs. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Path` | At most **1024** characters (`ActiveHealthCheckConstrains.PathMaxLength`). | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Path` | Must start with `/`, because it is combined with the destination address. | YARP at runtime |
| `Query` | At most **1024** characters (`ActiveHealthCheckConstrains.QueryMaxLength`) and must include the leading `?`. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Interval` | Optional; when set, must be a positive duration. | `HealthCheckValidator`, `HealthCheckContractValidator` |
| `Timeout` | Optional; when set, must be a positive duration. | `HealthCheckValidator`, `HealthCheckContractValidator` |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.
