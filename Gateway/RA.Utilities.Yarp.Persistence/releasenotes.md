# Release Notes

## Version 10.0.0
![Date Badge](https://img.shields.io/badge/Publish-7%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Persistence/10.0.0)

Initial release of `RA.Utilities.Yarp.Persistence`, a data-store-backed proxy configuration provider for YARP.

<!-- truncate -->

### ✨ New Features

* **`LoadFromDataBase()`**: Extension on YARP's `IReverseProxyBuilder` that registers `DataStoreProxyConfigProvider` as the singleton `IProxyConfigProvider` and keeps the builder chainable.
* **Data-store-backed provider**: Reads routes and clusters from `RA.Utilities.Yarp.Entities.IYarpDataStore`. The store is resolved from a fresh scope on every load, so scoped registrations such as `AddYarpSqliteDbContext` work behind the singleton provider.
* **Route mapping**: Route ID, order, cluster association (`ClusterId`), authorization, rate limiter, output cache, timeout, and CORS policies, timeout, maximum request body size, metadata, transforms ordered by position, and match criteria for methods, hosts, path, headers, and query parameters — including match modes and case sensitivity.
* **Cluster mapping**: Cluster ID, load balancing policy, metadata, destinations with metadata, session affinity with cookie settings, passive and active health checks, HTTP client settings with web proxy, and forwarder request settings. Missing optional sections map to `null`.
* **Change notifications**: Each configuration snapshot exposes an `IChangeToken`; reloading rebuilds the snapshot and signals the previous token so YARP picks up the new routes and clusters.

### 📚 Documentation

* [Package documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Persistence/): getting started, core concepts, mapping reference, and configuration.
* [Extensions documentation](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Persistence/Extensions/): the `LoadFromDataBase()` registration extension.
* [Troubleshooting & FAQ](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Persistence/troubleshooting): missing stores, schema, reload, and enum-mapping issues.

### 📝 Notes

* Requires .NET 10.0, YARP (`Yarp.ReverseProxy`), and an `IYarpDataStore` implementation such as [RA.Utilities.Yarp.EfSqlite](https://www.nuget.org/packages/RA.Utilities.Yarp.EfSqlite/).
* The provider does not create or seed the database schema; route and cluster data must already be persisted in the data store.
* Unknown header/query match modes, cookie secure policies, and same-site modes are rejected with `ArgumentOutOfRangeException` instead of silently mapping to a default.
