---
sidebar_position: 7
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteMetadataEntity

A single arbitrary key-value pair attached to a [RouteEntity](./RouteEntity.md). The combination of `RouteId` and
`Key` is unique.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteId` | `Guid` | Foreign key of the owning route. |
| `Key` | `string` | Metadata key. Required. |
| `Value` | `string` | Metadata value. Required. |
| `Route` | `RouteEntity?` | Navigation to the owning route. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var metadata = new RouteMetadataEntity
{
    Key = "environment",
    Value = "production"
};
```

When metadata is deleted together with its route, the delete cascades.
