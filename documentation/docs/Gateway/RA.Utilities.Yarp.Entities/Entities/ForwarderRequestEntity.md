---
sidebar_position: 20
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# ForwarderRequestEntity

Configures the outgoing requests a cluster's forwarder sends to its destinations.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the parent cluster. Required. |
| `ActivityTimeout` | `TimeSpan?` | Idle timeout between operations before the request is canceled. Defaults to 100 seconds. |
| `Version` | `string?` | Preferred outgoing HTTP version. Max length 5, e.g. `2`. |
| `VersionPolicy` | `System.Net.Http.HttpVersionPolicy?` | Version selection policy, e.g. request lower, upgrade, or exact. Defaults to request version or lower. |
| `AllowResponseBuffering` | `bool?` | Enables write buffering of responses; may break SSE scenarios. |
| `Cluster` | `ClusterEntity?` | Navigation to the parent cluster. |

## Usage Example

```csharp showLineNumbers
using System;
using System.Net.Http;
using RA.Utilities.Yarp.Entities;

var request = new ForwarderRequestEntity
{
    ActivityTimeout = TimeSpan.FromSeconds(60),
    Version = "2",
    VersionPolicy = HttpVersionPolicy.RequestVersionOrLower
};
```
