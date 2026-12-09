---
sidebar_position: 10
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# SessionAffinityCookieBaseContract

Describes the cookie that stores the session affinity key when the cluster's affinity policy is `Cookie`. The shape
mirrors ASP.NET Core's `CookieBuilder`/`CookieOptions`.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Path` | `string?` | No | The cookie path. |
| `Domain` | `string?` | No | The domain to associate the cookie with. |
| `HttpOnly` | `bool?` | No | Whether client-side script can access the cookie. Defaults to `true`. |
| `SecurePolicy` | `CookieSecurePolicy?` | No | The policy that determines `CookieOptions.Secure`. Defaults to `None`. |
| `SameSite` | `SameSiteMode?` | No | The cookie's SameSite attribute. Defaults to `Unspecified`. |
| `Expiration` | `TimeSpan?` | No | The lifespan of the cookie. |
| `MaxAge` | `TimeSpan?` | No | The max-age of the cookie. |
| `IsEssential` | `bool?` | No | Whether the cookie is essential; if `true`, consent-policy checks may be bypassed. Defaults to `false`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Path` | At most **1024** characters (`SessionAffinityCookieConstants.PathMaxLength`) when set. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `Domain` | At most **255** characters (`SessionAffinityCookieConstants.DomainMaxLength`) when set. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `SecurePolicy` | Must be a defined [`CookieSecurePolicy`](../../RA.Utilities.Yarp.Entities/Enums/CookieSecurePolicy.md) member when set. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `SameSite` | Must be a defined [`SameSiteMode`](../../RA.Utilities.Yarp.Entities/Enums/SameSiteMode.md) member when set. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `Expiration` | Optional duration; when set, must be positive. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |
| `MaxAge` | Optional duration; when set, must be positive. | `SessionAffinityValidator`, `SessionAffinityContractValidator` |

Cookie rules run nested inside the session affinity validators, which are registered through `AddContractsValidator()`.
