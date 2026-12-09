---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# RouteHeaderUpdateContract

Describes the replacement criteria of an existing header criterion in a route match. It omits `Name` because the entry
is already identified by the route and its position.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Values` | `string[]?` | No | Values to match. Ignored for `HeaderMatchMode.Exists` and `HeaderMatchMode.NotExists`. |
| `Mode` | `HeaderMatchMode?` | No | How values are compared. `null` means `ExactHeader`. |
| `IsCaseSensitive` | `bool?` | No | Whether the comparison is case-sensitive. `null` means case-insensitive (the YARP default). |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Values` | Required unless `Mode` is `Exists` or `NotExists`; a `null` `Mode` is treated as `ExactHeader`. | `RouteHeaderUpdateContractValidator` |
| `Values` | Must be omitted or empty when `Mode` is `Exists` or `NotExists`. | `RouteHeaderUpdateContractValidator` |
| `Mode` | Must be a defined [`HeaderMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/HeaderMatchMode.md) member when set. | `RouteHeaderUpdateContractValidator` |
| `Name` | Not part of this contract; use [`RouteHeaderBaseContract`](./RouteHeaderBaseContract.md) when creating a criterion. | — |

`RouteHeaderUpdateContractValidator` is registered through `AddContractsValidator()`.
