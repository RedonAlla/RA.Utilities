---
sidebar_position: 14
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# HttpClientBaseContract

Describes how the proxy communicates with a cluster's destination servers: TLS, connection limits, header encodings,
and the optional outbound proxy.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `SslProtocols` | `SslProtocols?` | No | TLS protocols to use. |
| `DangerousAcceptAnyServerCertificate` | `bool?` | No | Whether to ignore destination HTTPS certificate errors. Use only with self-signed certificates. |
| `MaxConnectionsPerServer` | `int?` | No | Maximum number of connections used when communicating with the destination server. |
| `WebProxy` | `WebProxyBaseContract?` | No | Optional web proxy used when communicating with the destination server. |
| `EnableMultipleHttp2Connections` | `bool?` | No | Whether extra HTTP/2 connections may be established when the concurrent-stream limit is reached. |
| `RequestHeaderEncoding` | `string?` | No | Encoding name for outgoing request headers, e.g. `utf-8` or `iso-8859-1`. |
| `ResponseHeaderEncoding` | `string?` | No | Encoding name for incoming response headers, e.g. `utf-8` or `iso-8859-1`. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `SslProtocols` | Must be a combination of defined `System.Security.Authentication.SslProtocols` values, e.g. `Tls12`, `Tls13`, or `Tls12 \| Tls13`. | Not enforced |
| `MaxConnectionsPerServer` | When set, must be greater than `0`; `SocketsHttpHandler` rejects zero or negative values. | `HttpClientValidator`, `HttpClientContractValidator` |
| `RequestHeaderEncoding` / `ResponseHeaderEncoding` | When set, at most **100** characters (`HttpClientConstants.RequestHeaderEncodingMaxLength` / `HttpClientConstants.ResponseHeaderEncodingMaxLength`) and must be resolvable by `Encoding.GetEncoding(string)`. Encodings outside .NET's built-in set (UTF-8, UTF-16, UTF-32, ASCII, Latin1) need `Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)` at startup. | `HttpClientValidator`, `HttpClientContractValidator` |
| `WebProxy` | Follows [`WebProxyBaseContract`](./WebProxyBaseContract.md) rules. | `HttpClientValidator`, `HttpClientContractValidator` |
| `DangerousAcceptAnyServerCertificate` | Should be `true` only for self-signed certificates. | Not enforced |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.
