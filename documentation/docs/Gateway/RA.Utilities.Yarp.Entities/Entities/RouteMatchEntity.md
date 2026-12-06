---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# RouteMatchEntity

Describes the matching criteria for a [RouteEntity](./RouteEntity.md): HTTP methods, host names, path pattern,
query parameters, and headers.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `RouteId` | `Guid` | Foreign key of the parent route (unique, one-to-one). |
| `Methods` | `List<string>?` | Optional HTTP methods to match, e.g. `GET`, `POST`. |
| `Hosts` | `List<RouteHostEntity>` | Host header criteria. Cascade delete. |
| `Path` | `string?` | Path pattern to match, e.g. `/orders/{**catch-all}`. Max length 1024. |
| `QueryParameters` | `List<RouteQueryParameterEntity>` | Query parameter criteria; all must match. Cascade delete. |
| `Headers` | `List<RouteHeaderEntity>` | Header criteria; all must match. Cascade delete. |
| `Route` | `RouteEntity?` | Navigation to the parent route. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

var match = new RouteMatchEntity
{
    Methods = ["GET"],
    Path = "/api/{**catch-all}",
    Hosts = [new RouteHostEntity { Host = "api.example.com" }],
    Headers = [new RouteHeaderEntity { Name = "X-Tenant", Values = ["acme"], Mode = HeaderMatchMode.ExactHeader }],
    QueryParameters = [new RouteQueryParameterEntity { Name = "v", Values = ["1"] }]
};
```
