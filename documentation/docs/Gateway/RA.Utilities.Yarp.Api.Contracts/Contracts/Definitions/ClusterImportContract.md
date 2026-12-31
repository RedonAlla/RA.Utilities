---
sidebar_position: 4
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# ClusterImportContract

A cluster entry of a YARP JSON configuration file. The `ClusterId` is the key of the `Clusters` map, so it is not part
of this contract.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `LoadBalancingPolicy` | `string?` | No | Load balancing policy. Defaults to `PowerOfTwoChoices`. |
| `SessionAffinity` | `SessionAffinityBaseContract?` | No | Session affinity configuration. |
| `HealthCheck` | `HealthCheckBaseContract?` | No | Health checking configuration. |
| `HttpClient` | `HttpClientBaseContract?` | No | Configuration for the HTTP client used to call destinations in this cluster. |
| `HttpRequest` | `ForwarderRequestBaseContract?` | No | Configuration for outgoing HTTP requests. |
| `Destinations` | `Dictionary<string, DestinationImportContract>?` | No | Destinations keyed by destination name. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe the cluster. |

## Validation Rules

Validation is delegated to the aggregate contract: the import service builds a `ClusterContract` with the map key as
`ClusterId` and the properties above (and destinations mapped to `DestinationBaseContract` with their map key as
`Name`), then runs `ClusterContractValidator`.

| Field | Rule | Enforced by |
| --- | --- | --- |
| Map key | Becomes `ClusterId`: required, **3–200** characters, and must not already exist in the store (case-sensitive). Existing ids fail the import as a conflict. | `ClusterContractValidator` and `IConfigurationTransferService.ImportAsync` |
| Map value | Must be a JSON object. A `null` entry fails with `Clusters['<ClusterId>'] = ["The cluster definition must not be null."]`. | `IConfigurationTransferService.ImportAsync` |
| `LoadBalancingPolicy` | Must be a registered policy; at most **200** characters. | `ClusterContractValidator` |
| `Destinations` | Required; each destination validated by `DestinationValidator` (address 5–2048 characters, unique sibling names case-sensitively, optional host/metadata). A `null` destination entry fails with `Clusters['<ClusterId>'].Destinations['<Name>'] = ["The destination definition must not be null."]`. | `ClusterContractValidator` and `IConfigurationTransferService.ImportAsync` |
| `SessionAffinity`, `HealthCheck`, `HttpClient`, `HttpRequest` | Validated by their nested base contract validators. | `ClusterContractValidator` |
| `Metadata` | Keys must not be blank and values must not be `null`. | `ClusterContractValidator` |

Errors are reported under `Clusters['<ClusterId>'].<path>`. See [Cluster validators](../../Validators/Cluster/index.mdx)
for rule details and messages.

## Usage Example

```json showLineNumbers
"orders-cluster": {
  "LoadBalancingPolicy": "RoundRobin",
  "Destinations": {
    "primary": { "Address": "http://localhost:5001/", "Health": "http://localhost:5001/health" }
  },
  "Metadata": { "team": "orders" }
}
```

## Related

- [`ClusterContract`](../Cluster/ClusterContract.md) — the aggregate contract that validates this entry.
- [`DestinationImportContract`](./DestinationImportContract.md) — values of `Destinations`.
- [`ReverseProxySectionContract`](./ReverseProxySectionContract.md) — the `Clusters` map.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — import and export behavior.
