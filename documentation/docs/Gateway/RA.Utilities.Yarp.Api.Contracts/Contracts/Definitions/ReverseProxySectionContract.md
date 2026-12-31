---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# ReverseProxySectionContract

The `ReverseProxy` section of a YARP JSON configuration file. Routes and clusters are maps keyed by their id.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Routes` | `Dictionary<string, RouteImportContract>?` | No | Route definitions keyed by `RouteId`. |
| `Clusters` | `Dictionary<string, ClusterImportContract>?` | No | Cluster definitions keyed by `ClusterId`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Routes`, `Clusters` | At least one route or cluster must be defined (`The configuration must define at least one route or cluster.`). | `IConfigurationTransferService.ImportAsync` |
| `Routes` values | Each value is mapped to a `RouteContract` with the map key as `RouteId` and validated by `RouteContractValidator`; errors are keyed `Routes['<RouteId>'].<path>`. | `RouteContractValidator` |
| `Clusters` values | Each value is mapped to a `ClusterContract` with the map key as `ClusterId` and validated by `ClusterContractValidator`; errors are keyed `Clusters['<ClusterId>'].<path>`. | `ClusterContractValidator` |
| `Routes` null values | A `null` route entry returns `Validation` with `Routes['<RouteId>'] = ["The route definition must not be null."]`. | `IConfigurationTransferService.ImportAsync` |
| `Clusters` null values | A `null` cluster entry returns `Validation` with `Clusters['<ClusterId>'] = ["The cluster definition must not be null."]`. | `IConfigurationTransferService.ImportAsync` |
| Keys | Route and cluster ids must be unique: .NET dictionary deserialization keeps the last value for duplicate JSON keys. | `System.Text.Json` |

## Usage Example

```json showLineNumbers
{
  "ReverseProxy": {
    "Routes": {
      "orders-api": { "ClusterId": "orders-cluster", "Match": { "Path": "/api/orders/{**catch-all}" } }
    },
    "Clusters": {
      "orders-cluster": { "Destinations": { "primary": { "Address": "http://localhost:5001/" } } }
    }
  }
}
```

## Related

- [`ProxyConfigFileContract`](./ProxyConfigFileContract.md) — file root containing this section.
- [`RouteImportContract`](./RouteImportContract.md) and [`ClusterImportContract`](./ClusterImportContract.md) — map values.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — import and export behavior.
