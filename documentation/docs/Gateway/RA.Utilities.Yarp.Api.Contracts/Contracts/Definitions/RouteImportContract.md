---
sidebar_position: 5
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# RouteImportContract

A route entry of a YARP JSON configuration file. The `RouteId` is the key of the `Routes` map, so it is not part of
this contract.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Match` | `RouteMatchBaseContract?` | No | Parameters used to match requests. Required by validation. |
| `Order` | `int?` | No | Optional route order; lower numbers take precedence over higher numbers. |
| `ClusterId` | `string?` | No | The `ClusterId` of the cluster that requests matching this route are proxied to. |
| `AuthorizationPolicy` | `string?` | No | Name of the authorization policy applied to the route. |
| `RateLimiterPolicy` | `string?` | No | Name of the rate-limiter policy applied to the route. |
| `OutputCachePolicy` | `string?` | No | Name of the output-cache policy applied to the route. |
| `TimeoutPolicy` | `string?` | No | Name of the timeout policy applied to the route. Must not be combined with `Timeout`. |
| `Timeout` | `TimeSpan?` | No | Timeout applied to the route, overriding system defaults. Must not be combined with `TimeoutPolicy`. |
| `CorsPolicy` | `string?` | No | Name of the CORS policy applied to the route. |
| `MaxRequestBodySize` | `long?` | No | Optional override for the maximum request body size in bytes; `-1` disables the limit for this route. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe the route. |
| `Transforms` | `Dictionary<string, string>[]?` | No | Parameters used to transform the request and response. |

## Validation Rules

Validation is delegated to the aggregate contract: the import service builds a `RouteContract` with the map key as
`RouteId` and the properties above, then runs `RouteContractValidator` (`ValidateAsync`).

| Field | Rule | Enforced by |
| --- | --- | --- |
| Map key | Becomes `RouteId`: required, **5–200** characters, and must not already exist in the store. Existing ids fail the import as a conflict. | `RouteContractValidator` and `IConfigurationTransferService.ImportAsync` |
| Map value | Must be a JSON object. A `null` entry fails with `Routes['<RouteId>'] = ["The route definition must not be null."]`. | `IConfigurationTransferService.ImportAsync` |
| `Match` | Required; validated by `RouteMatchValidator` using the route id (methods, hosts, path, headers, query parameters). | `RouteContractValidator` |
| Policies | `AuthorizationPolicy`, `RateLimiterPolicy`, `OutputCachePolicy`, `TimeoutPolicy`, and `CorsPolicy` must be registered (or reserved) and at most **200** characters. | `RouteContractValidator` |
| `Timeout` | When set, greater than zero, and `TimeoutPolicy` must be null or empty. Setting both fails with `Route '<RouteId>' cannot specify both Timeout and TimeoutPolicy.` | `RouteContractValidator` |
| `Transforms` | Non-empty dictionaries with non-whitespace keys and non-null values. | `RouteContractValidator` |
| `Metadata` | Keys must not be blank and values must not be `null`. | `RouteContractValidator` |
| `ClusterId` | When set, must reference a cluster defined in the same file or already present in the store (`Cluster '<ClusterId>' does not exist.`). | `IConfigurationTransferService.ImportAsync` |

Errors are reported under `Routes['<RouteId>'].<path>`. See [Route validators](../../Validators/Route/index.mdx) for
rule details and messages.

## Usage Example

```json showLineNumbers
"orders-api": {
  "ClusterId": "orders-cluster",
  "Match": {
    "Path": "/api/orders/{**catch-all}",
    "Methods": ["GET", "POST"]
  },
  "Timeout": "00:00:30",
  "Transforms": [
    { "PathRemovePrefix": "/api" }
  ]
}
```

## Related

- [`RouteContract`](../Route/RouteContract.md) — the aggregate contract that validates this entry.
- [`RouteMatchBaseContract`](../RouteMatchBaseContract.md) — match criteria used by `Match`.
- [`ReverseProxySectionContract`](./ReverseProxySectionContract.md) — the `Routes` map.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — import and export behavior.
