---
sidebar_position: 16
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# ForwarderRequestBaseContract

Describes settings for the outgoing requests the forwarder sends to destinations.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `ActivityTimeout` | `TimeSpan?` | No | How long a request may stay idle between operations before it is canceled. Defaults to 100 seconds. |
| `Version` | `Version?` | No | Preferred HTTP version of the outgoing request. Defaults to HTTP/2. |
| `VersionPolicy` | `HttpVersionPolicy?` | No | Policy for version selection, e.g. prefer downgrades or request an exact version. Defaults to `RequestVersionOrLower`. |
| `AllowResponseBuffering` | `bool?` | No | Whether the server may buffer the response before sending it to the client. Can break SSE scenarios. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `ActivityTimeout` | When set, must be a positive duration. | Not enforced |
| `Version` | When set, must be one of the supported HTTP versions: **1.0**, **1.1**, **2.0**, or **3.0**. | `ForwarderContractValidator<ForwarderRequestBaseContract>` |
| `VersionPolicy` | Must be a defined `System.Net.Http.HttpVersionPolicy` value. | `ForwarderContractValidator<ForwarderRequestBaseContract>` |
| `AllowResponseBuffering` | Should stay disabled for SSE (server-sent events) endpoints. | Not enforced |

`ForwarderContractValidator<T>` is registered through `AddContractsValidator()` for `ForwarderRequestBaseContract`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;

var forwarder = new ForwarderRequestBaseContract
{
    ActivityTimeout = TimeSpan.FromSeconds(60),
    Version = new Version(2, 0),
};
```
