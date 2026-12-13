---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Routes
```

# IRouteMatchQueryParameterService

Manages the request query parameter match criteria of a route. A criterion is identified by its **name**, and lookups by
name are case-insensitive. Unlike headers, this interface has no list or bulk operations.

## Methods

| Method | Returns | Description |
|---|---|---|
| `GetAsync(routeId, name, ct)` | `Result<RouteQueryParameterBaseContract>` | Gets one query parameter criterion by name. |
| `CreateAsync(routeId, request, ct)` | `Result<RouteQueryParameterBaseContract>` | Adds a query parameter criterion. |
| `UpdateAsync(routeId, name, request, ct)` | `Result` | Updates the values, mode, and case sensitivity of a criterion. |
| `DeleteAsync(routeId, name, ct)` | `Result` | Deletes one query parameter criterion. |

## Behavior

- **Defaults** — `Mode` defaults to `QueryParameterMatchMode.Exact` and `IsCaseSensitive` to `false` on create and
  update.
- **Lookup** — names are matched with `OrdinalIgnoreCase`; the stored casing is preserved and returned.
- **Not found** — `Get`, `Update`, and `Delete` return `NotFound` when the route or the named parameter is missing.
  `Create` returns `NotFound` only when the route is missing.
- **Reading all criteria** — there is no list method here. Fetch the route with
  [`IRouteService.GetAsync`](./IRouteService.md) and read `RouteContract.Match.QueryParameters`.
- **Duplicates** — the service does not pre-check duplicate names; a database unique index may raise a
  `DbUpdateException`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

var request = new RouteQueryParameterBaseContract
{
    Name = "version",
    Values = ["v1", "v2"],
    Mode = QueryParameterMatchMode.Exact,
    IsCaseSensitive = false,
};

Result<RouteQueryParameterBaseContract> created =
    await queryParameters.CreateAsync("orders-api", request, ct);

if (!created.Succeeded)
    return Results.NotFound();

Result deleted = await queryParameters.DeleteAsync("orders-api", "Version", ct);
```

## Related

- [`IRouteService`](./IRouteService.md) — reads the complete set of query parameters.
- [`RA.Utilities.Yarp.Entities.Enums`](../../../RA.Utilities.Yarp.Entities/Enums/index.mdx) —
  `QueryParameterMatchMode` members.
- [Routes folder](./index.mdx) — all route interfaces.
