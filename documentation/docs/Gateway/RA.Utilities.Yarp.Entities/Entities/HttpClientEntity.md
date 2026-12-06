---
sidebar_position: 18
---

```bash
Namespace: RA.Utilities.Yarp.Entities
```

# HttpClientEntity

Options used when communicating with the destinations of a [ClusterEntity](./ClusterEntity.md).

## Properties

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Primary key of the database record. |
| `ClusterId` | `Guid` | Foreign key of the parent cluster. Required. |
| `SslProtocols` | `System.Security.Authentication.SslProtocols?` | TLS protocols to use. |
| `DangerousAcceptAnyServerCertificate` | `bool?` | Ignores destination certificate errors. Use only with self-signed certificates. |
| `MaxConnectionsPerServer` | `int?` | Connection limit per destination server. |
| `WebProxy` | `WebProxyEntity?` | Optional outbound proxy. Cascade delete. |
| `EnableMultipleHttp2Connections` | `bool?` | Allows extra HTTP/2 connections when all streams are in use. |
| `RequestHeaderEncoding` | `string?` | Overrides the default ASCII request header encoding, e.g. `utf-8`. Max length 100. |
| `ResponseHeaderEncoding` | `string?` | Overrides the default Latin1 response header encoding, e.g. `utf-8`. Max length 100. |
| `Cluster` | `ClusterEntity?` | Navigation to the parent cluster. |

## Usage Example

```csharp showLineNumbers
using System.Security.Authentication;
using RA.Utilities.Yarp.Entities;

var httpClient = new HttpClientEntity
{
    SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
    MaxConnectionsPerServer = 100,
    EnableMultipleHttp2Connections = true,
    RequestHeaderEncoding = "utf-8"
};
```
