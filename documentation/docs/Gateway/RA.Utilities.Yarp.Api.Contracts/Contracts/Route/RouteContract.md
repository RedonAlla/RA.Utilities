---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteContract

Describes a route: the matching criteria (`Match`), the target cluster (`ClusterId`), and the policies, timeout, and
transforms applied to matching requests.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `RouteId` | `string?` | No | Globally unique identifier of the route. Required by `RouteContractValidator`; typically supplied by the API route or payload. |
| `Match` | `RouteMatchBaseContract?` | No | Parameters used to match requests. Required by `RouteContractValidator`. |
| `Order` | `int?` | No | Optional route order; lower numbers take precedence over higher numbers. |
| `ClusterId` | `string?` | No | Identifier of the cluster that matching requests are proxied to. |
| `AuthorizationPolicy` | `string?` | No | Name of the authorization policy applied to the route. |
| `RateLimiterPolicy` | `string?` | No | Name of the rate-limiter policy applied to the route. |
| `OutputCachePolicy` | `string?` | No | Name of the output-cache policy applied to the route. |
| `TimeoutPolicy` | `string?` | No | Name of the timeout policy applied to the route. Setting both `Timeout` and `TimeoutPolicy` is a YARP error. |
| `Timeout` | `TimeSpan?` | No | Timeout applied to the route, overriding system defaults. Setting both `Timeout` and `TimeoutPolicy` is a YARP error; granularity is milliseconds. |
| `CorsPolicy` | `string?` | No | Name of the CORS policy applied to the route. |
| `MaxRequestBodySize` | `long?` | No | Optional override for the maximum request body size in bytes; `-1` disables the limit for this route. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe the route. |
| `Transforms` | `Dictionary<string, string>[]?` | No | Request and response transform dictionaries, e.g. `["PathRemovePrefix"] = "/api"`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `RouteId` | Required; **5–200** characters (`RouteConstants.RouteIdMinLength` / `RouteConstants.RouteIdMaxLength`). | `RouteContractValidator` |
| `Match` | Required; when present, validated by `RouteMatchValidator` using the route's `RouteId` (see [`RouteMatchBaseContract`](../RouteMatchBaseContract.md)). | `RouteContractValidator` |
| `AuthorizationPolicy` | At most **200** characters (`RouteConstants.AuthorizationPolicyMaxLength`); must name a registered policy or a reserved `default`/`anonymous` name not registered by the application. Asynchronous. | `RouteContractValidator` via `AuthorizationPolicyPropertyValidator<T>` |
| `RateLimiterPolicy` | At most **200** characters (`RouteConstants.RateLimiterPolicyMaxLength`); must name a registered rate-limiter policy (case-sensitive) or the reserved `default`/`disable` name not registered by the application. | `RouteContractValidator` via `RateLimiterPolicyPropertyValidator<T>` |
| `OutputCachePolicy` | At most **200** characters (`RouteConstants.OutputCachePolicyMaxLength`); must name a policy registered through `AddOutputCache()` (case-insensitive). | `RouteContractValidator` via `OutputCachePolicyPropertyValidator<T>` |
| `TimeoutPolicy` | At most **200** characters (`RouteConstants.TimeoutPolicyMaxLength`); must name a registered timeout policy or the reserved `disable` name not registered by the application. | `RouteContractValidator` via `TimeoutPolicyNamePropertyValidator<T>` |
| `Timeout` | When set: `TotalMilliseconds` must be greater than `0`. The validator checks `Timeout` and `TimeoutPolicy` independently and does not reject setting both; YARP treats that combination as a configuration error. | `RouteContractValidator` |
| `CorsPolicy` | At most **200** characters (`RouteConstants.CorsPolicyMaxLength`); must name a registered policy or a reserved `default`/`disable` name not registered by the application. Asynchronous. | `RouteContractValidator` via `CorsPolicyPropertyValidator<T>` |
| `Transforms` | When set: each dictionary must be non-empty and every pair must have a non-whitespace key and non-null value. Failures are reported on `Transforms[index]` (`Transforms cannot be empty.` / `Transform entries require a name and a value.`). Transform keys are not validated against the transform catalog. | `RouteContractValidator` |
| `Metadata` | When set: keys must not be empty or whitespace and values must not be `null`. Key uniqueness is not checked here. | `RouteContractValidator` via `MustBeValidMetadata` |
| `Order`, `ClusterId`, `MaxRequestBodySize` | Not validated by the package. | Not enforced |

`RouteContractValidator` is registered as `IValidator<RouteContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md). Its constructor requires
`IAuthorizationPolicyProvider`, `ICorsPolicyProvider`, `IOptionsMonitor<RequestTimeoutOptions>`,
`IOptionsMonitor<RateLimiterOptions>`, and `IOptionsMonitor<OutputCacheOptions>`. Call `ValidateAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Route;

var route = new RouteContract
{
    RouteId = "orders-api",
    ClusterId = "orders-cluster",
    Match = new RouteMatchBaseContract
    {
        Path = "/api/orders/{**catch-all}",
        Methods = ["GET", "POST"],
    },
    Timeout = TimeSpan.FromSeconds(30),
    Transforms =
    [
        new Dictionary<string, string> { ["PathRemovePrefix"] = "/api" },
    ],
    Metadata = new Dictionary<string, string> { ["team"] = "orders" },
};
```

## Related

- [`RouteMatchBaseContract`](../RouteMatchBaseContract.md) — match criteria used by `Match`.
- [`RouteTransformContract`](./RouteTransformContract.md) — transform entries stored per route.
- [`IRouteService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Routes/IRouteService.md) — UI service that creates, replaces, and deletes routes.
- [Route validators](../../Validators/Route/index.mdx) — rule reference and property validators.
