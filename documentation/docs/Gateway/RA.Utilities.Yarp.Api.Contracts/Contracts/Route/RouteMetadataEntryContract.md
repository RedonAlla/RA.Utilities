---
sidebar_position: 7
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Route
```

# RouteMetadataEntryContract

Describes a single route metadata entry, including its key. Entries are sent inside
[`RouteMetadataMergeContract.Entries`](./RouteMetadataMergeContract.md).

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Key` | `string` | Yes | The metadata key. Must not be empty or whitespace. |
| `Value` | `string` | Yes | The metadata value. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Key`, `Value` | Required; payloads that omit them are rejected. | `System.Text.Json` |
| `Key` | Must not be empty or whitespace (`Metadata keys must not be empty or whitespace.`). | `RouteMetadataEntryContractValidator` |
| `Value` | Must not be `null` (`Metadata value for key '{Key}' must not be null.`); an empty string is allowed. | `RouteMetadataEntryContractValidator` |
| `Key` (collection) | When entries are sent inside `RouteMetadataMergeContract`, keys must be unique, compared case-sensitively. | `RouteMetadataMergeContractValidator` |

`RouteMetadataEntryContractValidator` is registered as `IValidator<RouteMetadataEntryContract>` (scoped) by
[`AddContractsValidator()`](../../Extensions/ServiceCollectionExtensions.md), and runs nested inside
`RouteMetadataMergeContractValidator`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Route;

var entry = new RouteMetadataEntryContract
{
    Key = "team",
    Value = "checkout",
};
```

## Related

- [`RouteMetadataMergeContract`](./RouteMetadataMergeContract.md) — merge payload that carries the entries.
- [`RouteMetadataContract`](./RouteMetadataContract.md) — value payload for updating one existing entry.
- [Route validators](../../Validators/Route/index.mdx) — rule reference.
