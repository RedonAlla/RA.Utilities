---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Routes
```

# IRouteTransformService

Manages the transform entries of a route. A transform is identified by its **position** and **key**: `Position` is the
zero-based index of the transform dictionary YARP applies, and `Key` is the transform name inside it.

## Methods

| Method | Returns | Description |
|---|---|---|
| `ListAsync(routeId, ct)` | `Result<IReadOnlyList<RouteTransformContract>>` | Lists transforms ordered by position, then key. |
| `GetAsync(routeId, position, key, ct)` | `Result<RouteTransformContract>` | Gets one transform by position and key. |
| `CreateAsync(routeId, request, ct)` | `Result<RouteTransformContract>` | Adds a transform entry. |
| `UpdateAsync(routeId, position, key, request, ct)` | `Result` | Replaces the value of an existing transform. |
| `ReplaceAllAsync(routeId, transforms, ct)` | `Result` | Replaces every transform entry of the route. |
| `DeleteAsync(routeId, position, key, ct)` | `Result` | Deletes one transform entry. |
| `DeleteAllAsync(routeId, ct)` | `Result` | Deletes every transform entry of the route. |

## Behavior

- **Identity** — position + key, compared with ordinal (case-sensitive) equality for the key.
- **Create** — returns `NotFound` when the route is missing, and `Validation` with
  `Errors["Key"] = ["Position and Key must be unique for a route."]` when the same position and key already exist.
  On success the stored contract is returned.
- **Not found** — `Get`, `Update`, and `Delete` return `NotFound` when the route or the transform is missing.
- **Empty collections** — `ListAsync`, `ReplaceAllAsync`, and `DeleteAllAsync` return `NotFound` when the route exists but
  has **no transforms**. Add the first transform with `CreateAsync`.
- **Update scope** — only `Value` changes; the position and key are the lookup criteria.
- **Bulk replace** — `ReplaceAllAsync` clears existing transforms and adds the supplied ones.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

var request = new RouteTransformContract
{
    Position = 0,
    Key = "RequestHeader",
    Value = "X-Forwarded-Host",
};

Result<RouteTransformContract> created =
    await transforms.CreateAsync("orders-api", request, ct);

if (!created.Succeeded)
    return Results.ValidationProblem(created.Error!.Errors!.ToDictionary(p => p.Key, p => p.Value));

var update = new RouteTransformUpdateContract { Value = "X-Original-Host" };
Result updated = await transforms.UpdateAsync("orders-api", 0, "RequestHeader", update, ct);

Result<IReadOnlyList<RouteTransformContract>> all = await transforms.ListAsync("orders-api", ct);
```

## Related

- [`IRouteService`](./IRouteService.md) — transforms are also replaced as part of the full route graph.
- [`RA.Utilities.Yarp.Persistence`](../../../RA.Utilities.Yarp.Persistence/index.mdx) — maps persisted transforms into
  YARP configuration.
- [Routes folder](./index.mdx) — all route interfaces.
