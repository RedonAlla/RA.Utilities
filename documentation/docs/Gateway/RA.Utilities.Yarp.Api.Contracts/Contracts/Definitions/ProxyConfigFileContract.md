---
sidebar_position: 2
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# ProxyConfigFileContract

Root of a YARP JSON configuration file. It wraps the `ReverseProxy` section; no other top-level sections are modelled.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `ReverseProxy` | `ReverseProxySectionContract?` | No | The proxy definitions contained in the file. Required by the import; a file without it is rejected with `The file must contain a 'ReverseProxy' section.` |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| Root | Must be valid JSON that deserializes to this contract; invalid JSON is rejected with `The file is not a valid JSON configuration: ...`. | `IConfigurationTransferService.ImportAsync` |
| `ReverseProxy` | Must be present. | `IConfigurationTransferService.ImportAsync` |
| Contents | Nested routes, clusters, and destinations are validated by the aggregate contract validators; see [Definitions](../index.mdx). | `ClusterContractValidator`, `RouteContractValidator` |

## Usage Example

```json showLineNumbers
{
  "ReverseProxy": {
    "Routes": {
      "orders-api": {
        "ClusterId": "orders-cluster",
        "Match": { "Path": "/api/orders/{**catch-all}" }
      }
    },
    "Clusters": {
      "orders-cluster": {
        "Destinations": {
          "primary": { "Address": "http://localhost:5001/" }
        }
      }
    }
  }
}
```

## Related

- [`ReverseProxySectionContract`](./ReverseProxySectionContract.md) — the section this root wraps.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — imports and exports this contract.
