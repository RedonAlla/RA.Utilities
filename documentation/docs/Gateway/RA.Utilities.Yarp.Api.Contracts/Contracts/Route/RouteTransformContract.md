---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteTransformContract

Describes a single transform entry of a route. Entries sharing the same `Position` belong to the same transform
dictionary, and `Key` identifies the transform within that dictionary.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Position` | `int` | No | Zero-based index of the transform dictionary in the route's transform list. Defaults to `0`. |
| `Key` | `string` | Yes | Transform key, e.g. `PathRemovePrefix`. |
| `Value` | `string` | Yes | Transform value, e.g. `/api`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Key`, `Value` | Required; payloads that omit them are rejected. | `System.Text.Json` |
| `Position` | Must be zero or greater (`Position must be zero or greater.`). | `RouteTransformContractValidator` |
| `Key` | Must not be empty (`Key is required.`). | `RouteTransformContractValidator` |
| `Value` | Must not be `null` (`Value is required.`); an empty string is allowed. | `RouteTransformContractValidator` |
| `Position`, `Key` (collection) | When transforms are sent as `RouteTransformContract[]`, `(Position, Key)` combinations must be unique (keys compared case-sensitively). Failure message: `Position and Key combinations must be unique.` | `RouteTransformsUpdateValidator` |

Both validators are registered as scoped `IValidator<T>` services by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md). Array failures use paths such as
`transforms[0].Position`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;

RouteTransformContract[] transforms =
[
    new RouteTransformContract { Position = 0, Key = "PathRemovePrefix", Value = "/api" },
    new RouteTransformContract { Position = 0, Key = "PathPrefix", Value = "/v1" },
];
```

## Related

- [`RouteTransformUpdateContract`](./RouteTransformUpdateContract.md) — new value for an existing transform entry.
- [`RouteContract`](./RouteContract.md) — `Transforms` dictionaries on the route.
- [`IRouteTransformService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Routes/IRouteTransformService.md) — UI service that manages transform entries by position and key.
- [Route validators](../../Validators/Route/index.mdx) — rule reference.
