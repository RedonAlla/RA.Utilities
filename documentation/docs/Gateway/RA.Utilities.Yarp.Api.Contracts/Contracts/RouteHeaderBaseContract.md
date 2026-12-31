---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# RouteHeaderBaseContract

Describes a request-header criterion inside a route match. The header is compared with
[`HeaderMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/HeaderMatchMode.md).

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Name` | `string` | Yes | Name of the header to match. |
| `Values` | `string[]?` | No | Values to match. Ignored for `HeaderMatchMode.Exists` and `HeaderMatchMode.NotExists`. |
| `Mode` | `HeaderMatchMode?` | No | How values are compared. `null` means `ExactHeader`. |
| `IsCaseSensitive` | `bool?` | No | Whether the comparison is case-sensitive. `null` means case-insensitive (the YARP default). |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Name` | Required and must be **3–200** characters (`RouteHeaderConstants.NameMinLength` / `RouteHeaderConstants.NameMaxLength`). | `RouteHeaderValidator` |
| `Values` | Required unless `Mode` is `Exists` or `NotExists`; a `null` `Mode` is treated as `ExactHeader`. There is no package limit on the number of entries. | `RouteHeaderValidator` |
| `Values` | Must be omitted or empty when `Mode` is `Exists` or `NotExists`. | `RouteHeaderValidator` |
| `Mode` | Must be a defined [`HeaderMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/HeaderMatchMode.md) member when set. | `RouteHeaderValidator` |
| `Name` (collection) | When headers are sent as an array, names must be unique case-insensitively. | `RouteMatchValidator`, `RouteHeadersUpdateValidator` |

`RouteHeaderValidator` is registered through `AddContractsValidator()` and also runs nested inside `RouteMatchValidator`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;

var header = new RouteHeaderBaseContract
{
    Name = "x-tenant",
    Values = ["acme"],
    Mode = HeaderMatchMode.ExactHeader,
};
```
