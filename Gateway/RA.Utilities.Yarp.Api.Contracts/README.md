# RA.Utilities.Yarp.Api.Contracts

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.Api.Contracts.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.Api.Contracts.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Shared API contracts for the **RA.Utilities YARP** (Yet Another Reverse Proxy) gateway packages. The package defines the request and response models exchanged through the gateway administration API, so the gateway and its clients compile against the same strongly typed contract instead of duplicating DTOs.

The `RA.Utilities.Yarp.Api.Contracts.Base` namespace ships strongly typed models for route matching (`RouteMatchBaseContract`, header and query parameter base/update contracts), destinations and metadata, session affinity and its cookie, health checks (aggregate, active, passive), the HTTP client and web proxy, and forwarder request settings. Properties are nullable unless marked `required`, so a payload can describe only what an update changes; matching modes reuse the `RA.Utilities.Yarp.Entities.Enums` types, and health check policies keep YARP's defaults.

The remaining namespaces complete the administration API surface:

- `RA.Utilities.Yarp.Api.Contracts.Cluster` — `ClusterContract`, `ClusterPatchContract`, `ClusterMetadataContract`, `ClusterMetadataMergeContract`, and `ClusterMetadataEntryContract`.
- `RA.Utilities.Yarp.Api.Contracts.Route` — `RouteContract`, transform entries, `RouteMetadataContract`, `RouteMetadataMergeContract`, and `RouteMetadataEntryContract`.
- `RA.Utilities.Yarp.Api.Contracts.Definitions` — YARP JSON configuration file contracts used for import and export.
- `RA.Utilities.Yarp.Api.Contracts.Topology` — the read-only route-to-cluster-to-destination snapshot served to the UI.

See the [Contracts documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Contracts/) for every contract, its properties, and its validation rules.

Requires **.NET 10.0**, `RA.Utilities.Yarp.Entities`, `Yarp.ReverseProxy`, and `FluentValidation`.

## Validation

The package ships FluentValidation validators for the contracts. Register them once and resolve `IValidator<T>` from dependency injection:

```csharp
using RA.Utilities.Yarp.Api.Contracts.Extensions;

builder.Services.AddContractsValidator();
```

Resolve `IValidator<ClusterContract>` or `IValidator<RouteContract>` and call `ValidateAsync`; nested validators (match, header, query parameter, destinations, and policy rules) run automatically. Validation is opt-in, so invoke the validators in your endpoint or UI layer before persisting. See the [Extensions documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Extensions/ServiceCollectionExtensions/) for what `AddContractsValidator()` registers and requires, and the [Validators documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Validators/) for the full rule reference.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.Api.Contracts
```

Or through the NuGet Package Manager in Visual Studio.

## 📚 Documentation

Full documentation is available on the [docs site](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/).
