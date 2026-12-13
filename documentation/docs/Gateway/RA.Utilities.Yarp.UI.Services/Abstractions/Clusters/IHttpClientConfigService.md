---
sidebar_position: 6
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IHttpClientConfigService

Manages the optional HTTP client block used to call a cluster's destinations, including SSL, connection, encoding, and
web proxy settings. The block is **one-to-one** with the cluster.

## Methods

| Method | Returns | Description |
|---|---|---|
| `CreateAsync(clusterId, request, ct)` | `Result<HttpClientBaseContract>` | Creates the cluster's HTTP client block and returns it. |
| `GetAsync(clusterId, ct)` | `Result<HttpClientBaseContract>` | Gets the HTTP client block, including the web proxy. |
| `ReplaceAsync(clusterId, request, ct)` | `Result` | Replaces the existing HTTP client block. |
| `DeleteAsync(clusterId, ct)` | `Result` | Deletes the HTTP client block. |

## Behavior

- **Create** — returns `NotFound` when the cluster is missing and `Conflict` with
  `Cluster '<clusterId>' already has an HTTP client.` when the block already exists.
- **Get** — returns `NotFound` when the cluster or the block is missing.
- **Replace** — returns `NotFound` when the block does not exist; use `CreateAsync` for the first write.
- **Delete** — returns `NotFound` when the cluster or the block is absent.
- **Web proxy** — an optional `WebProxy` inside the contract is persisted and returned with the rest of the block.
- **Validation** — header encoding names, SSL protocol values, and proxy URIs are checked by the registered
  `HttpClientContractValidator`, not by this service.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

var request = new HttpClientBaseContract
{
    MaxConnectionsPerServer = 64,
    DangerousAcceptAnyServerCertificate = false,
    WebProxy = new WebProxyBaseContract
    {
        Address = "http://proxy.internal:8080",
        BypassOnLocal = true,
    },
};

Result<HttpClientBaseContract> created =
    await httpClients.CreateAsync("orders-cluster", request, ct);

return created.Succeeded
    ? Results.Ok(created.Value)
    : Results.Conflict(created.Error!.Message);
```

## Related

- [`IHttpRequestConfigService`](./IHttpRequestConfigService.md) — settings for the outgoing requests themselves.
- [`RA.Utilities.Yarp.Api.Contracts`](../../../RA.Utilities.Yarp.Api.Contracts/index.mdx) — full contract and validation
  rules.
- [Clusters folder](./index.mdx) — all cluster interfaces.
