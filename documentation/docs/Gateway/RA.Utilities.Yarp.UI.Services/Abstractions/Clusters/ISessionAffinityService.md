---
sidebar_position: 8
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# ISessionAffinityService

Manages the optional session affinity block of a cluster: the affinity policy, failure policy, key name, and cookie
settings. The block is **one-to-one** with the cluster.

## Methods

| Method | Returns | Description |
|---|---|---|
| `CreateAsync(clusterId, request, ct)` | `Result<SessionAffinityBaseContract>` | Creates the cluster's session affinity block and returns it. |
| `GetAsync(clusterId, ct)` | `Result<SessionAffinityBaseContract>` | Gets the session affinity block, including its cookie. |
| `ReplaceAsync(clusterId, request, ct)` | `Result` | Replaces the existing session affinity block. |
| `DeleteAsync(clusterId, ct)` | `Result` | Deletes the session affinity block. |

## Behavior

- **Create** — returns `NotFound` when the cluster is missing and `Conflict` with
  `Cluster '<clusterId>' already has session affinity.` when the block already exists.
- **Get** — returns `NotFound` when the cluster or the block is missing.
- **Replace** — returns `NotFound` when the block does not exist; use `CreateAsync` for the first write.
- **Delete** — returns `NotFound` when the cluster or the block is absent.
- **Cookie defaults** — `CookieSecurePolicy.None` and `SameSiteMode.Unspecified` apply when cookie values are omitted.
  Validation is handled by the registered `SessionAffinityContractValidator`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities.Enums;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

var request = new SessionAffinityBaseContract
{
    Enabled = true,
    Policy = "Cookie",
    AffinityKeyName = ".orders-affinity",
    Cookie = new SessionAffinityCookieBaseContract
    {
        HttpOnly = true,
        IsEssential = true,
        SameSite = SameSiteMode.Lax,
    },
};

Result<SessionAffinityBaseContract> created =
    await affinity.CreateAsync("orders-cluster", request, ct);

return created.Succeeded
    ? Results.Ok(created.Value)
    : Results.Conflict(created.Error!.Message);
```

## Related

- [`RA.Utilities.Yarp.Entities.Enums`](../../../RA.Utilities.Yarp.Entities/Enums/index.mdx) — `SameSiteMode` and
  `CookieSecurePolicy` used by cookie settings.
- [`RA.Utilities.Yarp.Api.Contracts`](../../../RA.Utilities.Yarp.Api.Contracts/index.mdx) — full contract and validation
  rules.
- [Clusters folder](./index.mdx) — all cluster interfaces.
