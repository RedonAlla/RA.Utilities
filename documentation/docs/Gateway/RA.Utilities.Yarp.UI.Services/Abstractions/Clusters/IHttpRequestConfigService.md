---
sidebar_position: 7
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IHttpRequestConfigService

Manages the optional forwarder request block of a cluster: activity timeout, HTTP version, version policy, and response
buffering. The block is **one-to-one** with the cluster.

## Methods

| Method | Returns | Description |
|---|---|---|
| `CreateAsync(clusterId, request, ct)` | `Result<ForwarderRequestBaseContract>` | Creates the cluster's forwarder request block and returns it. |
| `GetAsync(clusterId, ct)` | `Result<ForwarderRequestBaseContract>` | Gets the forwarder request block. |
| `ReplaceAsync(clusterId, request, ct)` | `Result` | Replaces the existing forwarder request block. |
| `DeleteAsync(clusterId, ct)` | `Result` | Deletes the forwarder request block. |

## Behavior

- **Create** — returns `NotFound` when the cluster is missing and `Conflict` with
  `Cluster '<clusterId>' already has an HTTP request.` when the block already exists.
- **Get** — returns `NotFound` when the cluster or the block is missing.
- **Replace** — returns `NotFound` when the block does not exist; use `CreateAsync` for the first write.
- **Delete** — returns `NotFound` when the cluster or the block is absent.
- **Defaults** — omitted properties keep YARP's forwarder defaults. Validation is handled by the registered
  `ForwarderContractValidator`.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using System;
using System.Net.Http;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

var request = new ForwarderRequestBaseContract
{
    ActivityTimeout = TimeSpan.FromSeconds(60),
    Version = "2.0",
    VersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
    AllowResponseBuffering = false,
};

Result<ForwarderRequestBaseContract> created =
    await requests.CreateAsync("orders-cluster", request, ct);

return created.Succeeded
    ? Results.Ok(created.Value)
    : Results.Conflict(created.Error!.Message);
```

## Related

- [`IHttpClientConfigService`](./IHttpClientConfigService.md) — how the proxy connects to destinations.
- [`RA.Utilities.Yarp.Api.Contracts`](../../../RA.Utilities.Yarp.Api.Contracts/index.mdx) — full contract and validation
  rules.
- [Clusters folder](./index.mdx) — all cluster interfaces.
