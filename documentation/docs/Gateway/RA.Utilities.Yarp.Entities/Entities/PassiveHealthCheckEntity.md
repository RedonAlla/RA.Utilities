---
sidebar_position: 17
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# PassiveHealthCheckEntity

Passive health check settings, owned by a [HealthCheckEntity](./HealthCheckEntity.md). A destination that fails
enough live requests becomes unhealthy until its reactivation period elapses.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `HealthCheckId` | `Guid` | Foreign key of the parent health check configuration. |
| `Enabled` | `bool?` | Whether passive checks apply. |
| `Policy` | `string?` | Passive health check policy. Max length 200. |
| `ReactivationPeriod` | `TimeSpan?` | Time before an unhealthy destination reverts to `Unknown` health. |
| `HealthCheck` | `HealthCheckEntity?` | Navigation to the parent configuration. |

## Usage Example

```csharp showLineNumbers
using System;
using RA.Utilities.Yarp.Entities;

var passive = new PassiveHealthCheckEntity
{
    Enabled = true,
    Policy = "TransportFailureRate",
    ReactivationPeriod = TimeSpan.FromMinutes(2)
};
```
