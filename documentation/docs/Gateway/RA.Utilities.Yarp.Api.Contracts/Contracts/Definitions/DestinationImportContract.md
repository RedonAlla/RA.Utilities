---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# DestinationImportContract

A destination entry of a YARP JSON configuration file. The destination name is the key of the `Destinations` map, so
it is not part of this contract.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Address` | `string?` | No | Address of this destination, e.g. `https://127.0.0.1:123/abcd1234/`. Required by validation. |
| `Health` | `string?` | No | Endpoint accepting active health check probes, e.g. `http://127.0.0.1:1234/`. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe this destination. |
| `Host` | `string?` | No | `Host` header value to pass to this destination. |

## Validation Rules

Validation is delegated to the aggregate contract: the import service maps each entry to a `DestinationBaseContract`
with its map key as `Name`, then `ClusterContractValidator` validates it with `DestinationValidator`.

| Field | Rule | Enforced by |
| --- | --- | --- |
| Map key | Becomes `Name`: required, and unique within the cluster (case-sensitive). | `DestinationValidator` |
| Map value | Must be a JSON object. A `null` entry fails with `Clusters['<ClusterId>'].Destinations['<Name>'] = ["The destination definition must not be null."]`. | `IConfigurationTransferService.ImportAsync` |
| `Address` | Required; **5–2048** characters; must be an absolute `http`/`https` URI. | `DestinationValidator` |
| `Health` | When set, must be an absolute `http`/`https` URI; at most **255** characters (`DestinationConstants.HostMaxLength`). | `DestinationValidator` |
| `Metadata` | Keys must not be blank and values must not be `null`. | `DestinationValidator` via `MustBeValidMetadata` |
| `Host` | When set, must be a host name with an optional port (for example `orders.internal` or `orders.internal:8080`); at most **255** characters (`DestinationConstants.HostMaxLength`). Schemes, paths, whitespace, and wildcards are rejected. | `DestinationValidator` |

Errors are reported under `Clusters['<ClusterId>'].Destinations['<Name>'].<path>`. See
[Cluster validators](../../Validators/Cluster/index.mdx) for rule details and messages.

## Usage Example

```json showLineNumbers
"Destinations": {
  "primary": {
    "Address": "http://localhost:5001/",
    "Health": "http://localhost:5001/health",
    "Host": "orders.internal"
  }
}
```

## Related

- [`DestinationBaseContract`](../DestinationBaseContract.md) — the base contract this entry maps to.
- [`ClusterImportContract`](./ClusterImportContract.md) — the `Destinations` map.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — import and export behavior.
