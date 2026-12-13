# Release Notes

## Version 10.0.0

![Date Badge](https://img.shields.io/badge/Publish-13%20December%202026-lightblue?logo=fastly&logoColor=white)

Initial release of `RA.Utilities.Yarp.UI.Services`, the application-service layer for the YARP gateway administration UI.

<!-- truncate -->

### ✨ New Features

* **Cluster services**: `IClusterService` for the cluster aggregate (list, get, create, replace, patch, delete), `IClusterMetadataService`, `IDestinationService`, and `IDestinationMetadataService` in `RA.Utilities.Yarp.UI.Services.Abstractions.Clusters`.
* **Cluster policy services**: one-to-one services for session affinity (`ISessionAffinityService`), health checks (`IHealthCheckService`), the HTTP client (`IHttpClientConfigService`), and the forwarder request (`IHttpRequestConfigService`). Each block is created once, then replaced; a second create returns `Conflict`.
* **Route services**: `IRouteService`, `IRouteMatchHeaderService`, `IRouteMatchQueryParameterService`, `IRouteMetadataService`, and `IRouteTransformService` in `RA.Utilities.Yarp.UI.Services.Abstractions.Routes`, including bulk replace/delete for headers and transforms.
* **Result-based failures**: `Result`, `Result<T>`, `Error`, and `ErrorKind` (`NotFound`, `Conflict`, `Validation`, `Invalid`) in the root namespace, so expected failures are returned instead of thrown. Validation errors carry field-level messages.
* **Configuration transfer**: `IConfigurationTransferService` imports and exports standard YARP JSON configuration files. Import validates every cluster and route, checks cross-references, rejects conflicts with existing IDs, and saves all-or-nothing. Route cluster references are resolved before any entity is added, so a failed import leaves nothing tracked.
* **Topology snapshot**: `ITopologyService` returns the compact route → cluster → destination graph used to render the gateway map.
* **DI registration**: `AddYarpUiServices()` registers all 15 services as scoped services and calls `AddContractsValidator()` to register the FluentValidation validators from `RA.Utilities.Yarp.Api.Contracts`.

### 📚 Documentation

* [Package documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/): features, service map, getting started, and failure handling.
* [Cluster services](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Clusters/): cluster, destination, metadata, and one-to-one policy pages.
* [Route services](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Routes/): route, match criteria, metadata, and transform pages.
* [Definitions](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Abstractions/Definitions/): import/export rules, JSON shape, and examples.
* [Results](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/Results/): `Result`, `Error`, and `ErrorKind` reference.
* [Troubleshooting & FAQ](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.UI.Services/troubleshooting): registration, validation, empty-collection, and import issues.

### 📝 Notes

* Requires .NET 10.0 and an `IYarpDataStore` implementation such as `RA.Utilities.Yarp.EfSqlite`. The package does not register a store or create the database schema.
* `AddYarpUiServices()` registers the contract validators but the CRUD services do not invoke them. Validate requests before writing; configuration import validates automatically.
* `IConfigurationTransferService` requires `Microsoft.AspNetCore.Http.Json.JsonOptions`. Web hosts provide it; other hosts must call `AddOptions()`.
* Expected failures are returned as `Result` errors, but infrastructure failures such as unique-key violations surface as EF Core `DbUpdateException`.
