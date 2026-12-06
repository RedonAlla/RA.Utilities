---
sidebar_position: 8
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteTransformEntity

A single key-value pair of a route transform. Pairs sharing a `Position` belong to the same transform dictionary;
the combination of `RouteId`, `Position`, and `Key` is unique.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteId` | `Guid` | Foreign key of the owning route. |
| `Position` | `int` | Zero-based index of the transform dictionary. Required. |
| `Key` | `string` | Transform key, e.g. `PathRemovePrefix`. Required. |
| `Value` | `string` | Transform value, e.g. `/api`. Required. |
| `Route` | `RouteEntity?` | Navigation to the owning route. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var transforms = new[]
{
    new RouteTransformEntity { Position = 0, Key = "PathRemovePrefix", Value = "/api" },
    new RouteTransformEntity { Position = 1, Key = "RequestHeader", Value = "X-Forwarded-Host" }
};
```

All pairs with `Position = 0` form one transform dictionary; pairs with `Position = 1` form the next.
