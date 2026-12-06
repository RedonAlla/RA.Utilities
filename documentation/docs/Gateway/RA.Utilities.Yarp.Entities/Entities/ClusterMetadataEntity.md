---
sidebar_position: 12
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# ClusterMetadataEntity

A single arbitrary key-value pair attached to a [ClusterEntity](./ClusterEntity.md). The combination of `ClusterId`
and `Key` is unique.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the owning cluster. |
| `Key` | `string` | Metadata key. Required. |
| `Value` | `string` | Metadata value. Required. |
| `Cluster` | `ClusterEntity?` | Navigation to the owning cluster. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var metadata = new ClusterMetadataEntity
{
    Key = "owner",
    Value = "platform-team"
};
```
