---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteEntity

Describes a route that matches incoming requests through [RouteMatchEntity](./RouteMatchEntity.md) and proxies
matching requests to the cluster identified by `ClusterId`.

A route is the top of the route graph: it owns one match, any number of metadata entries and transforms, and
optionally references a cluster.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteId` | `string` | Globally unique route name. Required, max length 200, unique index. |
| `Match` | `RouteMatchEntity` | Matching criteria. Required, one-to-one, cascade delete. |
| `Order` | `int?` | Route precedence; lower numbers win. |
| `ClusterId` | `Guid?` | Foreign key of the target cluster. Set to `NULL` when the cluster is deleted. |
| `AuthorizationPolicy` | `string?` | Authorization policy name; `"Default"` enables the default policy, `"Anonymous"` disables checks. Max length 200. |
| `RateLimiterPolicy` | `string?` | Rate limiter policy name; `"Disable"` turns rate limiting off. Max length 200. |
| `OutputCachePolicy` | `string?` | Output cache policy name. Max length 200. |
| `TimeoutPolicy` | `string?` | Timeout policy name. Cannot be combined with `Timeout`. Max length 200. |
| `Timeout` | `TimeSpan?` | Route timeout in milliseconds. Cannot be combined with `TimeoutPolicy`. |
| `CorsPolicy` | `string?` | CORS policy name; `"Default"` enables the default policy, `"Disable"` refuses preflight requests. Max length 200. |
| `MaxRequestBodySize` | `long?` | Request body limit in bytes; overrides the server default, `-1` disables the limit. |
| `Metadata` | `List<RouteMetadataEntity>` | Arbitrary key-value pairs. Cascade delete. |
| `Transforms` | `List<RouteTransformEntity>` | Request/response transforms. Cascade delete. |
| `Cluster` | `ClusterEntity?` | Navigation to the target cluster. |

## Usage Example

```csharp showLineNumbers
using System;
using RA.Utilities.Yarp.Entities;

var route = new RouteEntity
{
    RouteId = "orders-route",
    Order = 1,
    Match = new RouteMatchEntity
    {
        Path = "/orders/{**catch-all}",
        Methods = ["GET", "POST"]
    },
    AuthorizationPolicy = "Default",
    Timeout = TimeSpan.FromSeconds(30),
    Metadata =
    [
        new RouteMetadataEntity { Key = "owner", Value = "orders-team" }
    ],
    Transforms =
    [
        new RouteTransformEntity { Position = 0, Key = "PathRemovePrefix", Value = "/orders" }
    ]
};
```
