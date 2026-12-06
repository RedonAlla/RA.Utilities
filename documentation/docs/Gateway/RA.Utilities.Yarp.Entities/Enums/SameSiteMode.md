---
sidebar_position: 25
---

```bash
Namespace: RA.Utilities.Yarp.Entities.Enums
```

# SameSiteMode

Specifies when a session affinity cookie is sent with requests. Persisted as a string by
[SessionAffinityCookieEntity](../Entities/SessionAffinityCookieEntity.md).

## Values

| Value | Numeric | Description |
|---|---|---|
| `Unspecified` | -1 | No SameSite value is specified. Default. |
| `None` | 0 | The cookie is sent with all requests. |
| `Lax` | 1 | The cookie is sent with same-site requests and cross-site top-level navigation. |
| `Strict` | 2 | The cookie is sent only with same-site requests. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities.Enums;

var sameSite = SameSiteMode.Lax;
```
