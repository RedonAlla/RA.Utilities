---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteMetadataContract

Describes the value of a single route metadata entry. The entry's key is supplied separately by the API route that
identifies the entry, so this contract carries only the value.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Value` | `string` | Yes | The metadata value. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Value` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Value` | No package-level length limit. | Not enforced |

No package validator covers `RouteMetadataContract`; the contract relies on `System.Text.Json` for the required
member. Metadata rules on the aggregate `RouteContract.Metadata` dictionary are enforced by `RouteContractValidator`,
but this standalone update payload has no FluentValidation validator.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;

var metadata = new RouteMetadataContract
{
    Value = "orders",
};
```

## Related

- [`RouteContract`](./RouteContract.md) — route metadata dictionaries on the aggregate payload.
- [`IRouteMetadataService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Routes/IRouteMetadataService.md) — consumes this contract in `UpdateAsync`.
