---
sidebar_position: 14
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# SessionAffinityCookieEntity

Cookie settings for [SessionAffinityEntity](./SessionAffinityEntity.md) when its `Policy` is `Cookie`. Mirrors
`CookieBuilder`/`CookieOptions`. The cookie enums are persisted as strings.

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `SessionAffinityId` | `Guid` | Foreign key of the parent session affinity configuration. |
| `Path` | `string?` | Cookie path. Max length 1024. |
| `Domain` | `string?` | Cookie domain. Max length 255. |
| `HttpOnly` | `bool?` | Whether the cookie is hidden from client-side scripts. Defaults to `true`. |
| `SecurePolicy` | [`CookieSecurePolicy`](../Enums/CookieSecurePolicy.md)? | How the `Secure` flag is applied. Defaults to `None`. Stored as string, max 50. |
| `SameSite` | [`SameSiteMode`](../Enums/SameSiteMode.md)? | SameSite attribute. Defaults to `Unspecified`. Stored as string, max 50. |
| `Expiration` | `TimeSpan?` | Cookie lifespan. |
| `MaxAge` | `TimeSpan?` | Cookie max-age. |
| `IsEssential` | `bool?` | Whether consent policy checks may be bypassed. Defaults to `false`. |
| `SessionAffinity` | `SessionAffinityEntity?` | Navigation to the parent configuration. |

## Usage Example

```csharp showLineNumbers
using System;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Entities.Enums;

var cookie = new SessionAffinityCookieEntity
{
    Path = "/",
    Domain = "example.com",
    HttpOnly = true,
    SecurePolicy = CookieSecurePolicy.Always,
    SameSite = SameSiteMode.Lax,
    Expiration = TimeSpan.FromHours(8)
};
```
