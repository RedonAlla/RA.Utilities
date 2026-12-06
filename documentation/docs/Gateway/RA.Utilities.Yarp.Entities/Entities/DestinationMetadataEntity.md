---
sidebar_position: 11
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# DestinationMetadataEntity

A single arbitrary key-value pair attached to a [DestinationEntity](./DestinationEntity.md). The combination of
`DestinationId` and `Key` is unique.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `DestinationId` | `Guid` | Foreign key of the owning destination. |
| `Key` | `string` | Metadata key. Required. |
| `Value` | `string` | Metadata value. Required. |
| `Destination` | `DestinationEntity?` | Navigation to the owning destination. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var metadata = new DestinationMetadataEntity
{
    Key = "weight",
    Value = "2"
};
```
