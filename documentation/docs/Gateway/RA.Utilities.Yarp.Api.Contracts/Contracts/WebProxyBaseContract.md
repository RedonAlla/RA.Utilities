---
sidebar_position: 15
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# WebProxyBaseContract

Describes the optional HTTP proxy used by a cluster's HTTP client, mirroring the settings of a `System.Net.WebProxy`
instance.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Address` | `string?` | No | The URI of the proxy server. |
| `BypassOnLocal` | `bool?` | No | Whether to bypass the proxy for local addresses. Defaults to `false`. |
| `UseDefaultCredentials` | `bool?` | No | Whether `CredentialCache.DefaultCredentials` are sent with requests. Defaults to `false`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Address` | Required when `WebProxy` is supplied: at most **2048** characters (`WebProxyConstants.AddressMaxLength`) and must be an absolute `http` or `https` URI, e.g. `http://proxy.example.com:8080`. | `HttpClientValidator`, `HttpClientContractValidator` |
| `BypassOnLocal` | Optional; when omitted, `false` is used. | Not enforced |
| `UseDefaultCredentials` | Optional; when omitted, `false` is used. | Not enforced |

Web proxy rules run nested inside the HTTP client validators, which are registered through `AddContractsValidator()`.
