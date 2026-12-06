---
sidebar_position: 9
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# ClusterEntity

A cluster is a group of equivalent destinations plus the policies applied to traffic sent to them. Routes reference
a cluster through `RouteEntity.ClusterId`.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `string` | Globally unique cluster name. Required, max length 200, unique index. |
| `LoadBalancingPolicy` | `string?` | Destination selection policy, e.g. `RoundRobin`. Max length 200. |
| `SessionAffinity` | `SessionAffinityEntity?` | Sticky routing configuration. Cascade delete. |
| `HealthCheck` | `HealthCheckEntity?` | Active/passive health checking configuration. Cascade delete. |
| `HttpClient` | `HttpClientEntity?` | Outbound HTTP client configuration. Cascade delete. |
| `HttpRequest` | `ForwarderRequestEntity?` | Outgoing request configuration. Cascade delete. |
| `Metadata` | `List<ClusterMetadataEntity>` | Arbitrary key-value pairs. Cascade delete. |
| `Destinations` | `List<DestinationEntity>` | Upstream endpoints. Cascade delete. |
| `Routes` | `List<RouteEntity>` | Routes that proxy to this cluster. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var cluster = new ClusterEntity
{
    ClusterId = "catalog-cluster",
    LoadBalancingPolicy = "RoundRobin",
    Destinations =
    [
        new DestinationEntity { Name = "catalog-1", Address = "https://catalog-1.internal/" },
        new DestinationEntity { Name = "catalog-2", Address = "https://catalog-2.internal/" }
    ],
    Metadata = [new ClusterMetadataEntity { Key = "zone", Value = "eu-west" }]
};
```
