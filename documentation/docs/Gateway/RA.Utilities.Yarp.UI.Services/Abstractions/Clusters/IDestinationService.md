---
sidebar_position: 3
---

```bash
Namespace: RA.Utilities.Yarp.UI.Services.Abstractions.Clusters
```

# IDestinationService

Manages the destinations of a cluster. Destination names are unique **case-sensitively** within a cluster, and every
operation returns `NotFound` when the owning cluster does not exist.

## Methods

| Method | Returns | Description |
|---|---|---|
| `CreateAsync(clusterId, request, ct)` | `Result<string>` | Adds a destination and returns its name. |
| `GetAsync(clusterId, destinationName, ct)` | `Result<DestinationBaseContract>` | Gets a destination, including its metadata. |
| `ReplaceAsync(clusterId, destinationName, request, ct)` | `Result` | Replaces an existing destination. |
| `DeleteAsync(clusterId, destinationName, ct)` | `Result` | Deletes a destination. |

## Behavior

- **Create** — returns `NotFound` when the cluster is missing, and `Validation` with
  `Errors["Name"] = ["Name must be unique (case-sensitive)."]` when another destination in the cluster already has that
  name. On success the created name is returned.
- **Get** — returns the destination with its metadata dictionary; `NotFound` when the cluster or destination is
  missing.
- **Replace** — validates that `request.Name` equals `destinationName` and returns
  `Name in the body must match '<destinationName>'.` under `Errors["Name"]` when it does not. It then returns `NotFound`
  for a missing cluster/destination, and the same uniqueness `Validation` error when the name belongs to another
  destination.
- **Delete** — returns `NotFound` when the cluster or destination is missing.
- **Validation** — `Address` is required and must be an absolute HTTP(S) URI, but that rule is enforced by the
  registered `DestinationContractValidator`, not by this service. Validate before calling.
- **Persistence** — each successful call performs one `SaveChangesAsync`.

## Usage Example

```csharp showLineNumbers
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

var destination = new DestinationBaseContract
{
    Name = "orders-a",
    Address = "https://orders-a.internal/",
    Metadata = new Dictionary<string, string> { ["zone"] = "eu-west-1a" },
};

Result<string> created = await destinations.CreateAsync("orders-cluster", destination, ct);

if (!created.Succeeded)
{
    Error error = created.Error!;

    return error.Kind == ErrorKind.Validation
        ? Results.ValidationProblem(error.Errors!.ToDictionary(p => p.Key, p => p.Value))
        : Results.NotFound();
}

Console.WriteLine($"Created destination '{created.Value}'.");
```

## Related

- [`IDestinationMetadataService`](./IDestinationMetadataService.md) — update or delete a single metadata entry.
- [`IClusterService`](./IClusterService.md) — destinations are also replaced as part of the cluster graph.
- [Clusters folder](./index.mdx) — all cluster interfaces.
