---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteHeaderEntity

A header criterion owned by a [RouteMatchEntity](./RouteMatchEntity.md). At least one configured value must match,
according to [HeaderMatchMode](../Enums/HeaderMatchMode.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteMatchId` | `Guid` | Foreign key of the parent match. |
| `Name` | `string` | Header name (case-insensitive). Required, max length 200, unique within the route match. |
| `Values` | `List<string>?` | Acceptable values; only one must match. May be empty only for `Exists`/`NotExists`. |
| `Mode` | `HeaderMatchMode` | How values are compared. Defaults to `HeaderMatchMode.ExactHeader`. |
| `IsCaseSensitive` | `bool` | `true` uses ordinal comparison; `false` ignores case. Defaults to `false`. |
| `RouteMatch` | `RouteMatchEntity?` | Navigation to the parent match. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

var header = new RouteHeaderEntity
{
    Name = "X-Api-Version",
    Values = ["2"],
    Mode = HeaderMatchMode.ExactHeader,
    IsCaseSensitive = false
};
```
