# RA.Utilities.Yarp.UI.Services

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.UI.Services.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.UI.Services.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Provides the service layer for the **RA.Utilities YARP** (Yet Another Reverse Proxy) **gateway administration UI**.
UI components and endpoints get typed, injectable services for clusters, destinations, policies, routes, import/export,
and topology, backed by `RA.Utilities.Yarp.Entities.IYarpDataStore` instead of writing EF Core queries directly.

Every operation returns `Result` or `Result<T>` with an `Error` classified as `NotFound`, `Conflict`, `Validation`, or
`Invalid`, so expected failures do not throw.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.UI.Services
dotnet add package RA.Utilities.Yarp.EfSqlite # or your own IYarpDataStore implementation
```

Or through the NuGet Package Manager in Visual Studio.

Requires **.NET 10.0** and an `IYarpDataStore` implementation. The package depends on
[RA.Utilities.Yarp.Api.Contracts](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/) for the request and
response models.

## Usage

Register a data store and the UI services, then inject an interface:

```csharp
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.EfSqlite.Extensions;
using RA.Utilities.Yarp.UI.Services;
using RA.Utilities.Yarp.UI.Services.Abstractions.Clusters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddYarpSqliteDbContext("Data Source=yarp.db");
builder.Services.AddYarpUiServices();

var app = builder.Build();

app.MapGet("/api/clusters", async (IClusterService clusters, CancellationToken ct) =>
{
    Result<IReadOnlyList<ClusterContract>> result = await clusters.ListAsync(ct);
    return result.Succeeded ? Results.Ok(result.Value) : Results.Problem(result.Error!.Message);
});
```

`AddYarpUiServices()` registers 15 scoped services and the contract validators from
`RA.Utilities.Yarp.Api.Contracts`. It does not register the data store or create the database schema.

## What's included

* **Clusters** — `IClusterService`, `IClusterMetadataService`, `IDestinationService`, `IDestinationMetadataService`, plus one-to-one configuration services for session affinity, health checks, the HTTP client, and the forwarder request.
* **Routes** — `IRouteService`, `IRouteMatchHeaderService`, `IRouteMatchQueryParameterService`, `IRouteMetadataService`, and `IRouteTransformService`.
* **Definitions** — `IConfigurationTransferService` for all-or-nothing import and export of standard YARP JSON configuration files.
* **Topology** — `ITopologyService` for a compact route → cluster → destination snapshot.
* **Results** — `Result`, `Result<T>`, `Error`, and `ErrorKind`.

The CRUD services enforce identity and uniqueness rules only (missing resources, duplicate names, one-to-one conflicts).
FluentValidation validates `IClusterMetadataService.MergeAsync` and `IRouteMetadataService.MergeAsync` payloads and
configuration import automatically; for other writes, validate requests with the registered `IValidator<T>`
implementations before calling the service.

## 📚 Documentation

Full documentation is available on the [docs site](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/):

| Page | Contents |
|---|---|
| [Package overview](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/) | Features, service map, getting started, and result handling. |
| [Clusters](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/) | Cluster, destination, metadata, and one-to-one policy services. |
| [Routes](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Routes/) | Route, match criteria, metadata, and transform services. |
| [Definitions](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/) | Import/export rules and examples. |
| [Topology](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Topology/) | The read-only topology snapshot. |
| [Results](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Results/) | `Result`, `Error`, and `ErrorKind` reference. |
| [Extensions](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Extensions/) | What `AddYarpUiServices()` registers. |
| [Troubleshooting](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/troubleshooting) | Common registration, validation, and import issues. |
