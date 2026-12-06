---
sidebar_position: 13
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# SessionAffinityEntity

Sticky routing options for a [ClusterEntity](./ClusterEntity.md): a client keeps hitting the same destination,
identified by a cookie or header value named by `AffinityKeyName`.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the parent cluster. |
| `Enabled` | `bool?` | Whether session affinity is enabled. |
| `Policy` | `string?` | Affinity policy, e.g. `Cookie` or `CustomHeader`. Max length 200. |
| `FailurePolicy` | `string?` | Behavior when the affinitized destination is unavailable, e.g. `Redistribute`. Max length 200. |
| `AffinityKeyName` | `string` | Cookie or header name storing the affinity value. Required, max length 200. |
| `Cookie` | `SessionAffinityCookieEntity?` | Cookie settings when `Policy` is `Cookie`. Cascade delete. |
| `Cluster` | `ClusterEntity?` | Navigation to the parent cluster. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var affinity = new SessionAffinityEntity
{
    Enabled = true,
    Policy = "Cookie",
    FailurePolicy = "Redistribute",
    AffinityKeyName = "ARRAffinity",
    Cookie = new SessionAffinityCookieEntity
    {
        Path = "/",
        HttpOnly = true,
        IsEssential = true
    }
};
```

Keep `AffinityKeyName` unique across clusters to avoid affinity conflicts.
