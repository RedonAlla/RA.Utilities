---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteTransformUpdateContract

Describes the new value of a single transform entry of a route. Position and key are supplied by the API route or
request that identifies the entry, so this contract carries only the replacement value.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Value` | `string` | Yes | Transform value, e.g. `/api`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Value` | Required; payloads that omit it are rejected. | `System.Text.Json` |
| `Value` | Must not be `null` (`Value is required.`); an empty string is allowed. | `RouteTransformUpdateContractValidator` |

`RouteTransformUpdateContractValidator` is registered as `IValidator<RouteTransformUpdateContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md).

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;

var update = new RouteTransformUpdateContract
{
    Value = "/v2",
};
```

## Related

- [`RouteTransformContract`](./RouteTransformContract.md) — full transform entry with position and key.
- [`IRouteTransformService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Routes/IRouteTransformService.md) — UI service that consumes the update contract.
- [Route validators](../../Validators/Route/index.mdx) — rule reference.
