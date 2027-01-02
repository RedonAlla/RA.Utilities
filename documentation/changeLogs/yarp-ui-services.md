---
title: RA.Utilities.Yarp.UI.Services
authors: [RedonAlla]
date: 2026-12-31
---

## Version 10.1.1
![Date Badge](https://img.shields.io/badge/Publish-02%20January%202027-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.1.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/10.1.1)

`IClusterMetadataService.MergeAsync` and `IRouteMetadataService.MergeAsync` now take typed merge contracts and validate metadata keys before merging.

<!-- truncate -->

### ⚠️ Breaking Changes

* **`IClusterMetadataService.MergeAsync` input**: the `Dictionary<string, string>` parameter is replaced by `ClusterMetadataMergeContract`, whose `Entries` collection holds `ClusterMetadataEntryContract` items (`Key` and `Value`). Pass `new ClusterMetadataMergeContract { Entries = [new() { Key = "team", Value = "checkout" }] }` instead of a dictionary.
* **`IRouteMetadataService.MergeAsync` input**: the `Dictionary<string, string>` parameter is replaced by `RouteMetadataMergeContract`, whose `Entries` collection holds `RouteMetadataEntryContract` items (`Key` and `Value`). Pass `new RouteMetadataMergeContract { Entries = [new() { Key = "team", Value = "checkout" }] }` instead of a dictionary.

### ✨ Improvements

* **Metadata merge validation**: `IClusterMetadataService.MergeAsync` runs `ClusterMetadataMergeContractValidator` and `IRouteMetadataService.MergeAsync` runs `RouteMetadataMergeContractValidator` before writing. Duplicate keys (case-sensitive, `StringComparer.Ordinal`) return a `Validation` error with `Errors["Entries"] = ["Metadata keys must be unique (case-sensitive)."]`; blank keys and `null` values fail on `Entries[i].Key` / `Entries[i].Value`. Invalid input is rejected before the cluster or route lookup or any change tracking.

### 📝 Notes

* **Dependency update**: requires `RA.Utilities.Yarp.Api.Contracts` 10.1.0, which adds `ClusterMetadataMergeContract`, `ClusterMetadataEntryContract`, `RouteMetadataMergeContract`, `RouteMetadataEntryContract`, and their validators.

## Version 10.1.0
![Date Badge](https://img.shields.io/badge/Publish-01%20January%202027-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.1.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/10.1.0)

`Error.NotFound` now requires a human-readable message, and every `NotFound` result returned by the services names the missing resource.

<!-- truncate -->

### ⚠️ Breaking Changes

* **`Error.NotFound(string message)`**: the factory method now requires a message instead of creating a message-less not-found error. Code that only reads `Error.Message` from service results needs no change; code that constructs `Error.NotFound()` directly (for example tests or custom error mapping) must pass a message.

### ✨ Improvements

* **Descriptive `NotFound` messages**: every `NotFound` from the cluster, destination, route, metadata, match, transform, and policy services includes a message identifying the missing resource, for example `Cluster 'orders-cluster' was not found.`, `Route 'orders-api' has no transforms.`, or `Metadata key 'Owner' was not found for cluster 'orders-cluster'.`

## Version 10.0.2
![Date Badge](https://img.shields.io/badge/Publish-31%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.2-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/10.0.2)

Configuration import now reports validation errors for `null` definition entries instead of throwing.

<!-- truncate -->

### 🐛 Bug Fixes

* **Null definition entries**: `IConfigurationTransferService.ImportAsync` rejects `null` route, cluster, and destination entries with a `Validation` error keyed `Routes['<routeId>']`, `Clusters['<clusterId>']`, or `Clusters['<clusterId>'].Destinations['<name>']` (`The ... definition must not be null.`), returning them together with contract validation errors instead of throwing `NullReferenceException`.

### 📝 Notes

* **Dependency update**: requires `RA.Utilities.Yarp.Api.Contracts` 10.0.1.

## Version 10.0.1
![Date Badge](https://img.shields.io/badge/Publish-13%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/10.0.1)

Duplicate handling for destinations, route match headers, and query parameters now tolerates pre-existing stored duplicates and rejects new duplicates with a `Validation` error.

<!-- truncate -->

### 🐛 Bug Fixes

* **Duplicate handling**: destination and route match header/query-parameter get/update/delete lookups take the first match, so stored duplicates no longer throw `InvalidOperationException`; `IDestinationService.ReplaceAsync`, the header/query-parameter create methods, and header replace-all return a `Validation` error when a name already exists, comparing header and query-parameter names case-insensitively.

### 📝 Notes

* **Dependency update**: requires `RA.Utilities.Yarp.Api.Contracts` 10.0.1, which references `RA.Utilities.Yarp.Entities` 10.0.2 with the new match-criteria unique indexes.

## Version 10.0.0

![Date Badge](https://img.shields.io/badge/Publish-13%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/10.0.0)

Initial release of `RA.Utilities.Yarp.UI.Services`, the application-service layer for the YARP gateway administration UI.

<!-- truncate -->

### ✨ New Features

* **Cluster services**: `IClusterService` for the cluster aggregate (list, get, create, replace, patch, delete), `IClusterMetadataService`, `IDestinationService`, and `IDestinationMetadataService` in `RA.Utilities.Yarp.UI.Services.Abstractions.Clusters`.
* **Cluster policy services**: one-to-one services for session affinity (`ISessionAffinityService`), health checks (`IHealthCheckService`), the HTTP client (`IHttpClientConfigService`), and the forwarder request (`IHttpRequestConfigService`). A second create returns `Conflict`; use replace to change an existing block.
* **Route services**: `IRouteService`, `IRouteMatchHeaderService`, `IRouteMatchQueryParameterService`, `IRouteMetadataService`, and `IRouteTransformService` in `RA.Utilities.Yarp.UI.Services.Abstractions.Routes`, including bulk replace/delete for headers and transforms.
* **Result-based failures**: `Result`, `Result<T>`, `Error`, and `ErrorKind` (`NotFound`, `Conflict`, `Validation`, `Invalid`) in the root namespace. Validation errors carry field-level messages keyed by contract property.
* **Configuration transfer**: `IConfigurationTransferService` imports and exports standard YARP JSON configuration files, with FluentValidation, cross-reference checks, conflict detection, and all-or-nothing persistence. Route cluster references are resolved before any entity is added, so a failed import leaves nothing tracked.
* **Topology snapshot**: `ITopologyService` returns the compact route → cluster → destination graph used to render the gateway map.
* **DI registration**: `AddYarpUiServices()` registers all 15 services as scoped services and registers the contract validators from `RA.Utilities.Yarp.Api.Contracts`.

### 📚 Documentation

* [Package documentation](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/): features, service map, getting started, failure handling, and import/export.
* [Cluster services](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/): index page plus one page per interface, with method tables, error semantics, and examples.
* [Route services](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Routes/): route, match criteria, metadata, and transform pages.
* [Definitions](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/): import/export rules, JSON shape, and examples.
* [Topology](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Topology/): the read-only topology snapshot.
* [Results](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Results/): `Result`, `Error`, `ErrorKind`, and their HTTP mapping.
* [Extensions](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Extensions/): what `AddYarpUiServices()` registers and what it requires.
* [Troubleshooting & FAQ](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/troubleshooting): registration, validation, empty-collection, and import issues.

### 📝 Notes

* Requires .NET 10.0 and an `IYarpDataStore` implementation such as `RA.Utilities.Yarp.EfSqlite`. The package does not register a store or create the schema.
* The CRUD services do not run validators automatically; use the registered `IValidator<T>` implementations before writing. Configuration import validates automatically.
* `IConfigurationTransferService` requires `Microsoft.AspNetCore.Http.Json.JsonOptions`. Web hosts provide it; other hosts must call `AddOptions()`.
* Infrastructure failures such as unique-key violations surface as EF Core `DbUpdateException` instead of a `Result` error.
