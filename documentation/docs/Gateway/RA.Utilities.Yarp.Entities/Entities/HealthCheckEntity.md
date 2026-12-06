---
sidebar_position: 15
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# HealthCheckEntity

Health checking configuration for a [ClusterEntity](./ClusterEntity.md), combining passive and active probes.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the parent cluster. Required. |
| `Passive` | `PassiveHealthCheckEntity?` | Passive probe settings. Cascade delete. |
| `Active` | `ActiveHealthCheckEntity?` | Active probe settings. Cascade delete. |
| `AvailableDestinationsPolicy` | `string?` | Policy that selects which destinations may receive traffic. Max length 200. |
| `Cluster` | `ClusterEntity?` | Navigation to the parent cluster. |

## Usage Example

```csharp showLineNumbers
using System;
using RA.Utilities.Yarp.Entities;

var healthCheck = new HealthCheckEntity
{
    AvailableDestinationsPolicy = "HealthyOrPanic",
    Active = new ActiveHealthCheckEntity
    {
        Enabled = true,
        Interval = TimeSpan.FromSeconds(10),
        Timeout = TimeSpan.FromSeconds(3),
        Path = "/health"
    },
    Passive = new PassiveHealthCheckEntity
    {
        Enabled = true,
        Policy = "TransportFailureRate",
        ReactivationPeriod = TimeSpan.FromMinutes(5)
    }
};
```
