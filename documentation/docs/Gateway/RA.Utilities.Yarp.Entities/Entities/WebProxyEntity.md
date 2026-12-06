---
sidebar_position: 19
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# WebProxyEntity

Configuration used to construct a `System.Net.WebProxy` instance for a
[HttpClientEntity](./HttpClientEntity.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `HttpClientId` | `Guid` | Foreign key of the parent HTTP client configuration. |
| `Address` | `string?` | URI of the proxy server. Max length 2048. |
| `BypassOnLocal` | `bool?` | Bypasses the proxy for local addresses. Defaults to `false`. |
| `UseDefaultCredentials` | `bool?` | Sends `CredentialCache.DefaultCredentials` with requests. Defaults to `false`. |
| `HttpClient` | `HttpClientEntity?` | Navigation to the parent HTTP client configuration. |

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Entities;

var webProxy = new WebProxyEntity
{
    Address = "http://proxy.internal:3128",
    BypassOnLocal = true,
    UseDefaultCredentials = true
};
```
