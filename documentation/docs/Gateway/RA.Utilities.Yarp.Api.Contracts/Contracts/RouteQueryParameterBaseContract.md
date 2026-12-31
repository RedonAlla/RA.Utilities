---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# RouteQueryParameterBaseContract

Describes a request query parameter criterion inside a route match. The parameter is compared with
[`QueryParameterMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/QueryParameterMatchMode.md).

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Name` | `string` | Yes | Name of the query parameter to match. |
| `Values` | `string[]?` | No | Values to match. Ignored for `QueryParameterMatchMode.Exists`. |
| `Mode` | `QueryParameterMatchMode?` | No | How values are compared. `null` means `Exact`. |
| `IsCaseSensitive` | `bool?` | No | Whether the comparison is case-sensitive. `null` means case-insensitive (the YARP default). |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Name` | Required and must be **1–200** characters (`RouteQueryParameterConstants.NameMinLength` / `RouteQueryParameterConstants.NameMaxLength`). | `RouteQueryParameterContractValidator`, `RouteQueryParameterValidator` |
| `Values` | Required unless `Mode` is `Exists`; a `null` `Mode` is treated as `Exact`. | `RouteQueryParameterContractValidator`, `RouteQueryParameterValidator` |
| `Values` | Must be omitted or empty when `Mode` is `Exists`. | `RouteQueryParameterContractValidator`, `RouteQueryParameterValidator` |
| `Mode` | Must be a defined [`QueryParameterMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/QueryParameterMatchMode.md) member when set. | `RouteQueryParameterContractValidator`, `RouteQueryParameterValidator` |
| `Name` (collection) | When query parameters are sent as an array, names must be unique case-insensitively. | `RouteMatchValidator`, `RouteQueryParametersUpdateValidator` |

`RouteQueryParameterContractValidator` is registered through `AddContractsValidator()`; `RouteQueryParameterValidator` runs nested inside `RouteMatchValidator`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;

var parameter = new RouteQueryParameterBaseContract
{
    Name = "v",
    Values = ["1"],
    Mode = QueryParameterMatchMode.Exact,
};
```
