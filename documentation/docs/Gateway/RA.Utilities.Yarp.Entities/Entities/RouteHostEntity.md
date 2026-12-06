---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteHostEntity

A host header criterion owned by a [RouteMatchEntity](./RouteMatchEntity.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteMatchId` | `Guid` | Foreign key of the parent match. |
| `Host` | `string` | Host to match. Supports wildcards and ports; do not use punycode for unicode host names. Required, max length 255. |
| `RouteMatch` | `RouteMatchEntity?` | Navigation to the parent match. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var hosts = new[]
{
    new RouteHostEntity { Host = "api.example.com" },
    new RouteHostEntity { Host = "*.example.com:5001" }
};
```
