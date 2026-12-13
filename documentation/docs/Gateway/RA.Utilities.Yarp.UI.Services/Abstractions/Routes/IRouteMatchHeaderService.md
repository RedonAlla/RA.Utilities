---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Routes
```

# IRouteMatchHeaderService

Manages the request header match criteria of a route. A header criterion is identified by its **name**, and lookups by
name are case-insensitive.

## Methods

| Method | Returns | Description |
|---|---|---|
| `ListAsync(routeId, ct)` | `Result<IReadOnlyList<RouteHeaderBaseContract>>` | Lists header criteria ordered by name. |
| `GetAsync(routeId, name, ct)` | `Result<RouteHeaderBaseContract>` | Gets one header criterion by name. |
| `CreateAsync(routeId, request, ct)` | `Result<RouteHeaderBaseContract>` | Adds a header criterion. |
| `UpdateAsync(routeId, name, request, ct)` | `Result` | Updates the values, mode, and case sensitivity of a criterion. |
| `ReplaceAllAsync(routeId, headers, ct)` | `Result` | Replaces every header criterion of the route. |
| `DeleteAsync(routeId, name, ct)` | `Result` | Deletes one header criterion. |
| `DeleteAllAsync(routeId, ct)` | `Result` | Deletes every header criterion of the route. |

## Behavior

- **Defaults** — `Mode` defaults to `HeaderMatchMode.ExactHeader` and `IsCaseSensitive` to `false` on create,
  update, and replace-all.
- **Lookup** — header names are matched with `OrdinalIgnoreCase`; the stored casing is preserved and returned.
- **Not found** — `Get`, `Update`, and `Delete` return `NotFound` when the route or the named header is missing.
  `Create` returns `NotFound` only when the route is missing.
- **Empty collections** — `ListAsync`, `ReplaceAllAsync`, and `DeleteAllAsync` return `NotFound` when the route exists but
  has **no header criteria**. Add the first criterion with `CreateAsync`.
- **Bulk replace** — `ReplaceAllAsync` clears the existing criteria and adds the supplied ones. It does not merge.
- **Duplicates** — the service does not pre-check duplicate header names; a database unique index may raise a
  `DbUpdateException`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

var request = new RouteHeaderBaseContract
{
    Name = "X-Tenant",
    Values = ["acme", "globex"],
    Mode = HeaderMatchMode.HeaderPrefix,
    IsCaseSensitive = false,
};

Result<RouteHeaderBaseContract> created =
    await headers.CreateAsync("orders-api", request, ct);

if (!created.Succeeded)
    return Results.NotFound();

// Update the values of the same criterion (name lookup is case-insensitive).
var update = new RouteHeaderUpdateContract
{
    Values = ["acme"],
    Mode = HeaderMatchMode.ExactHeader,
};

Result updated = await headers.UpdateAsync("orders-api", "x-tenant", update, ct);
```

## Related

- [`IRouteService`](./IRouteService.md) — headers are also replaced as part of the full route graph.
- [`RA.Utilities.Yarp.Entities.Enums`](../../../RA.Utilities.Yarp.Entities/Enums/index.mdx) — `HeaderMatchMode`
  members.
- [Routes folder](./index.mdx) — all route interfaces.
