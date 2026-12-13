---
sidebar_position: 1
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Routes
```

# IRouteService

Manages the route aggregate: identifier, matching criteria, cluster association, policies, metadata, and transforms.
Read operations return the **complete** route graph.

## Methods

| Method | Returns | Description |
|---|---|---|
| `ListAsync(ct)` | `Result<IReadOnlyList<RouteContract>>` | Lists routes ordered by `RouteId`, each with its full graph. |
| `GetAsync(routeId, ct)` | `Result<RouteContract>` | Gets one route with its full graph. |
| `CreateAsync(request, ct)` | `Result<RouteContract>` | Creates a route and returns the stored contract. |
| `ReplaceAsync(routeId, request, ct)` | `Result` | Replaces the full route configuration. |
| `DeleteAsync(routeId, ct)` | `Result` | Deletes a route. |

## Behavior

- **Full graph** — reads include the match (methods, hosts, path, headers, query parameters), metadata, and transforms.
  `ClusterId` is resolved to the cluster's string identifier.
- **Empty results** — `ListAsync` returns a successful empty list when no routes exist.
- **Create** — returns `Conflict` with `Route 'orders-api' already exists.` when the route ID is taken. The `ClusterId` is
  resolved against stored clusters: an unknown, non-empty value returns `Validation` with
  `Errors["ClusterId"] = ["Cluster '<id>' does not exist."]`. A route with no cluster association is allowed.
- **Replace** — requires `request.RouteId` to equal `routeId`; otherwise returns `Validation` with
  `RouteId in the body must match '<routeId>'.` under `Errors["RouteId"]`. Returns `NotFound` for a missing route, and
  validates a changed `ClusterId` the same way as create. The whole graph is replaced.
- **Delete** — returns `NotFound` when the route does not exist.
- **Validation** — route paths, HTTP methods, policies, and timeouts are checked by the registered
  `RouteContractValidator`; the service only enforces identity and cluster existence.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Routes;

var request = new RouteContract
{
    RouteId = "orders-api",
    ClusterId = "orders-cluster",
    Match = new RouteMatchBaseContract
    {
        Path = "/api/orders/{**catch-all}",
        Methods = ["GET", "POST"],
    },
};

Result<RouteContract> created = await routes.CreateAsync(request, ct);

if (!created.Succeeded)
{
    return created.Error!.Kind switch
    {
        ErrorKind.Conflict => Results.Conflict(created.Error.Message),
        ErrorKind.Validation => Results.ValidationProblem(
            created.Error.Errors!.ToDictionary(p => p.Key, p => p.Value)),
        _ => Results.BadRequest(created.Error.Message),
    };
}

return Results.Created($"/api/routes/{created.Value.RouteId}", created.Value);
```

## Related

- [`IRouteMatchHeaderService`](./IRouteMatchHeaderService.md) and
  [`IRouteMatchQueryParameterService`](./IRouteMatchQueryParameterService.md) — edit match criteria individually.
- [`IRouteMetadataService`](./IRouteMetadataService.md) and [`IRouteTransformService`](./IRouteTransformService.md) —
  edit metadata and transforms individually.
- [Routes folder](./index.mdx) — all route interfaces.
