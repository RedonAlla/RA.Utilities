---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# RouteMatchBaseContract

Describes the matching criteria of a route: which requests the route applies to. A route pairs these criteria with a
route id and a target cluster (carried by other parts of the administration API). Individual criteria are optional so a
payload can describe only what it changes.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Methods` | `string[]?` | No | HTTP methods to match, e.g. `GET`, `POST`. A request must use one of them. |
| `Hosts` | `string[]?` | No | Host header values to match. Supports wildcards and ports; do not use punycode for unicode host names. |
| `Path` | `string?` | No | Path pattern to match, e.g. `/api/{**catch-all}`. |
| `QueryParameters` | `RouteQueryParameterBaseContract[]?` | No | Query parameter criteria. All of them must match. |
| `Headers` | `RouteHeaderBaseContract[]?` | No | Header criteria. All of them must match. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Path`, `Hosts`, `Methods` | At least one of the three must be set. | `RouteMatchValidator` |
| `Path` | When set, maximum length is **1024** (`RouteMatchConstants.PathMaxLength`), it must be a valid route pattern, and it must start with `/`. | `RouteMatchValidator` |
| `Hosts` | Each entry must be `host[:port]` with an optional `*.` wildcard prefix; IPv6 hosts use brackets. Schemes, paths, and punycode (`xn--`) host names are rejected. | `RouteMatchValidator` |
| `Methods` | When set, each entry must be supported (`HEAD`, `OPTIONS`, `GET`, `PUT`, `POST`, `PATCH`, `DELETE`, `TRACE`, `QUERY`) and unique (case-insensitive). | `RouteMatchValidator` |
| `Headers` | Each entry follows [`RouteHeaderBaseContract`](./RouteHeaderBaseContract.md) rules, and header `Name` values across the array must be unique (case-insensitive). | `RouteHeaderValidator` and `RouteMatchValidator` (nested) |
| `QueryParameters` | Each entry follows [`RouteQueryParameterBaseContract`](./RouteQueryParameterBaseContract.md) rules, and query parameter `Name` values across the array must be unique (case-insensitive). | `RouteQueryParameterValidator` and `RouteMatchValidator` (nested) |

`RouteMatchValidator` runs nested inside `RouteContractValidator`, which is registered through `AddContractsValidator()`.
