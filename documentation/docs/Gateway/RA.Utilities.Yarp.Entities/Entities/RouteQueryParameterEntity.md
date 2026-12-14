---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteQueryParameterEntity

A query parameter criterion owned by a [RouteMatchEntity](./RouteMatchEntity.md). At least one configured value must
match, according to [QueryParameterMatchMode](../Enums/QueryParameterMatchMode.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteMatchId` | `Guid` | Foreign key of the parent match. |
| `Name` | `string` | Query parameter name (case-insensitive). Required, max length 200, unique within the route match. |
| `Values` | `List<string>?` | Acceptable values. |
| `Mode` | `QueryParameterMatchMode` | How values are compared. Defaults to `QueryParameterMatchMode.Exact`. |
| `IsCaseSensitive` | `bool` | `true` uses ordinal comparison; `false` ignores case. Defaults to `false`. |
| `RouteMatch` | `RouteMatchEntity?` | Navigation to the parent match. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

var parameter = new RouteQueryParameterEntity
{
    Name = "currency",
    Values = ["EUR", "USD"],
    Mode = QueryParameterMatchMode.Exact
};
```
