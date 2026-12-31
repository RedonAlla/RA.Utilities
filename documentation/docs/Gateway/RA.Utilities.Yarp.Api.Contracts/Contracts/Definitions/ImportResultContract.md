---
sidebar_position: 7
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Definitions
```

# ImportResultContract

The ids of the definitions imported from a configuration file, returned by
`IConfigurationTransferService.ImportAsync` on success.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Clusters` | `string[]` | No | The `ClusterId`s of the imported clusters. Defaults to an empty array. |
| `Routes` | `string[]` | No | The `RouteId`s of the imported routes. Defaults to an empty array. |

## Validation Rules

No package validator applies. This contract is produced by the import service and describes already-validated
definitions. Both arrays preserve the order of the imported file's `Clusters` and `Routes` maps.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Definitions;

var result = new ImportResultContract
{
    Clusters = ["orders-cluster"],
    Routes = ["orders-api"],
};
```

## Related

- [`ProxyConfigFileContract`](./ProxyConfigFileContract.md) — the file being imported.
- [`IConfigurationTransferService`](../../../RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/IConfigurationTransferService.md) — returns this contract from `ImportAsync`.
