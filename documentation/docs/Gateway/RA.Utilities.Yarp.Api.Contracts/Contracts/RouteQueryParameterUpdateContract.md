---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# RouteQueryParameterUpdateContract

Describes the replacement criteria of an existing query parameter criterion in a route match. It omits `Name` because
the entry is already identified by the route and its position.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Values` | `string[]?` | No | Values to match. Ignored for `QueryParameterMatchMode.Exists`. |
| `Mode` | `QueryParameterMatchMode?` | No | How values are compared. `null` means `Exact`. |
| `IsCaseSensitive` | `bool?` | No | Whether the comparison is case-sensitive. `null` means case-insensitive (the YARP default). |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Values` | Required unless `Mode` is `Exists`; a `null` `Mode` is treated as `Exact`. | `RouteQueryParameterUpdateContractValidator` |
| `Values` | Must be omitted or empty when `Mode` is `Exists`. | `RouteQueryParameterUpdateContractValidator` |
| `Mode` | Must be a defined [`QueryParameterMatchMode`](../../RA.Utilities.Yarp.Entities/Enums/QueryParameterMatchMode.md) member when set. | `RouteQueryParameterUpdateContractValidator` |
| `Name` | Not part of this contract; use [`RouteQueryParameterBaseContract`](./RouteQueryParameterBaseContract.md) when creating a criterion. | — |

`RouteQueryParameterUpdateContractValidator` is registered through `AddContractsValidator()`.
