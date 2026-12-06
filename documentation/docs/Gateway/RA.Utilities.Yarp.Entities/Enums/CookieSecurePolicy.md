---
sidebar_position: 24
---

```bash
Namespace: RA.Utilities.Yarp.Entities.Enums
```

# CookieSecurePolicy

Specifies how the `Secure` flag is applied to session affinity authentication cookies. Persisted as a string by
[SessionAffinityCookieEntity](../Entities/SessionAffinityCookieEntity.md).

## Values

| Value | Numeric | Description |
|---|---|---|
| `SameAsRequest` | 0 | HTTPS requests get a secure cookie; HTTP requests get a cookie returned on both HTTP and HTTPS. |
| `Always` | 1 | The `Secure` flag is always set. Use when the login page and all authenticated pages are HTTPS. |
| `None` | 2 | The `Secure` flag is never set. Not recommended outside local development. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities.Enums;

var policy = CookieSecurePolicy.Always;
```
