---
sidebar_position: 16
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# ActiveHealthCheckEntity

Active health probe settings, owned by a [HealthCheckEntity](./HealthCheckEntity.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `HealthCheckId` | `Guid` | Foreign key of the parent health check configuration. |
| `Enabled` | `bool?` | Whether active probes run. |
| `Interval` | `TimeSpan?` | Probe interval. |
| `Timeout` | `TimeSpan?` | Probe timeout after which a destination is considered unhealthy. |
| `Policy` | `string?` | Active health check policy. Max length 200. |
| `Path` | `string?` | Probe endpoint path. Max length 1024. |
| `Query` | `string?` | Query string appended to the probe, including the leading `?`. Max length 1024. |
| `HealthCheck` | `HealthCheckEntity?` | Navigation to the parent configuration. |

## Usage Example

```csharp showLineNumbers
using System;
using RA.Utilities.Yarp.Entities;

var active = new ActiveHealthCheckEntity
{
    Enabled = true,
    Interval = TimeSpan.FromSeconds(30),
    Timeout = TimeSpan.FromSeconds(5),
    Path = "/health/ready",
    Query = "?verbose=true"
};
```
