---
sidebar_position: 10
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# DestinationEntity

A single upstream endpoint inside a [ClusterEntity](./ClusterEntity.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the owning cluster. Required. |
| `Name` | `string` | Destination name. Required (`required` member). |
| `Address` | `string` | Destination address, e.g. `https://127.0.0.1:1234/abcd/`. Required, max length 2048. |
| `Health` | `string?` | Endpoint that accepts active health probes, e.g. `http://127.0.0.1:1234/`. Max length 2048. |
| `Metadata` | `List<DestinationMetadataEntity>` | Arbitrary key-value pairs. Cascade delete. |
| `Host` | `string?` | Host header sent to this destination when transforms do not set one. Max length 255. |
| `Cluster` | `ClusterEntity?` | Navigation to the owning cluster. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var destination = new DestinationEntity
{
    Name = "catalog-1",
    Address = "https://catalog-1.internal/",
    Health = "https://catalog-1.internal/health",
    Metadata = [new DestinationMetadataEntity { Key = "region", Value = "eu-west-1" }]
};
```
