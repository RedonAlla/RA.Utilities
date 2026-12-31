---
sidebar_position: 7
---

```bash
Namespace: RA.Utilities.Yarp.Api.Contracts.Base
```

# DestinationBaseContract

Describes a single upstream endpoint of a cluster: where it lives and which `Host` header travels with the forwarded
request.

## Properties

| Property | Type | Required | Description |
|---|---|---|---|
| `Name` | `string` | Yes | Destination name. Must be unique within the cluster. |
| `Address` | `string` | Yes | Destination address, e.g. `https://127.0.0.1:123/abcd1234/`. Initialized to an empty string. |
| `Health` | `string?` | No | Endpoint that accepts active health check probes, e.g. `http://127.0.0.1:1234/`. |
| `Metadata` | `Dictionary<string, string>?` | No | Arbitrary key-value pairs that further describe the destination. |
| `Host` | `string?` | No | `Host` header value to send to the destination, used as a fallback when request transforms do not set one. |

## Validation Rules

| Field | Rule | Enforced by |
| --- | --- | --- |
| `Name` | Required. | `DestinationContractValidator` |
| `Name` | Must be unique per cluster (case-sensitive). | `DestinationValidator` inside `ClusterContractValidator` |
| `Address` | Non-empty, **5–2048** characters (`DestinationConstants.AddressMinLength` / `DestinationConstants.AddressMaxLength`), and must be an absolute `http` or `https` URI. | `DestinationContractValidator` |
| `Health` | When set, at most **255** characters (`DestinationConstants.HostMaxLength`) and must be an absolute `http` or `https` URI. | `DestinationContractValidator` |
| `Host` | When set, at most **255** characters (`DestinationConstants.HostMaxLength`) and must be a host name with an optional port (`orders.internal`, `orders.internal:8080`, `[::1]:8080`). Schemes, paths, whitespace, and wildcards are rejected; failure message: `Host must be a host name with an optional port.` | `DestinationContractValidator` |
| `Metadata` | When set, keys must not be empty or whitespace and values must not be `null`. | `DestinationContractValidator` |
| `Metadata` | Keys must be unique per destination. | Store, not the validators |

Validators are registered as `IValidator<T>` by `AddContractsValidator()`; nested validators run as part of their parent contract.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;

var destination = new DestinationBaseContract
{
    Name = "catalog-1",
    Address = "https://catalog-1.internal/",
    Metadata = new Dictionary<string, string> { ["region"] = "eu-west" },
};
```
