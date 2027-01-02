# Release Notes

## Version 10.1.0

Cluster and route metadata merges now use typed contracts with FluentValidation, including a case-sensitive unique-key rule.

### ✨ New Features

* **`ClusterMetadataMergeContract`**: describes the metadata entries to add to or update on a cluster through `Entries` (`ClusterMetadataEntryContract[]`).
* **`ClusterMetadataEntryContract`**: a single cluster metadata entry with required `Key` and `Value`.
* **`RouteMetadataMergeContract`**: describes the metadata entries to add to or update on a route through `Entries` (`RouteMetadataEntryContract[]`).
* **`RouteMetadataEntryContract`**: a single route metadata entry with required `Key` and `Value`.
* **Metadata merge validators**: `ClusterMetadataMergeContractValidator` and `RouteMetadataMergeContractValidator` reject a `null` `Entries` collection and duplicate keys (compared case-sensitively, `StringComparer.Ordinal`; failure message `Metadata keys must be unique (case-sensitive).`), and validate each entry through `ClusterMetadataEntryContractValidator` / `RouteMetadataEntryContractValidator` (blank keys and `null` values).

### 📝 Notes

* `AddContractsValidator()` now registers 21 validators (was 17), including `IValidator<ClusterMetadataMergeContract>`, `IValidator<ClusterMetadataEntryContract>`, `IValidator<RouteMetadataMergeContract>`, and `IValidator<RouteMetadataEntryContract>`.

## Version 10.0.1

Validator fixes and coverage additions, plus validation documentation.

### 🐛 Bug Fixes

* **Cluster uniqueness check**: `ClusterContractValidator` now fails when the cluster ID already exists in the data store (the previous check was inverted).
* **Destination uniqueness**: `ClusterContractValidator` now compares destination names against the other destinations in the same cluster, case-sensitively, instead of against policy names.
* **Destination address**: `DestinationContractValidator` enforces the 5-character minimum length (`DestinationConstants.AddressMinLength`) and reports the correct field name in `Health` and `Address` length messages.
* **Response header encoding**: `HttpClientValidator<T>` now uses `HttpClientConstants.ResponseHeaderEncodingMaxLength` in its max-length message.
* **Route timeout conflict**: `RouteContractValidator` rejects routes that set both `Timeout` and `TimeoutPolicy` (failure on `Timeout`: `Route '{RouteId}' cannot specify both Timeout and TimeoutPolicy.`).
* **Destination host**: `DestinationContractValidator` validates `DestinationBaseContract.Host` as a host name with an optional port (including IPv4 and bracketed IPv6) instead of requiring an absolute HTTP URI.
* **Session affinity**: `SessionAffinityContractValidator` accepts unset (`null`) cookie `Expiration` and `MaxAge` durations while rejecting non-positive values, and both session affinity validators require `AffinityKeyName` to be at least **3** characters long.
* **Query parameter collections**: added `RouteQueryParametersUpdateValidator` for `RouteQueryParameterBaseContract[]`, rejecting duplicate names case-insensitively and validating each entry.

### ✨ New Features

* **Policy registration checks**: `RouteContractValidator` verifies `RateLimiterPolicy` and `OutputCachePolicy` against the policies registered in `RateLimiterOptions` and `OutputCacheOptions`, matching runtime reserved-name and case-sensitivity behavior.
* **Metadata validation**: cluster, destination, and route metadata dictionaries reject blank keys and `null` values.
* **Match duplicates**: `RouteMatchValidator` rejects duplicate header and query parameter names within a single match, case-insensitively.

### 📚 Documentation

* Added `AddContractsValidator()` reference covering the 17 registered validators, behavior, and required host services, plus the validator rule reference.
* Documented every contract in the Base, Cluster, Route, Definitions, and Topology namespaces, including updated validation rules.

### 📝 Notes

* `AddContractsValidator()` now registers 17 validators (was 16).
* `RouteContractValidator` requires `IOptionsMonitor<RateLimiterOptions>` and `IOptionsMonitor<OutputCacheOptions>` in addition to its existing dependencies; register `AddRateLimiter()` and `AddOutputCache()`.
* Requires .NET 10.0, `RA.Utilities.Yarp.Entities` 10.0.2, `Yarp.ReverseProxy`, and `FluentValidation`.

## Version 10.0.0

Initial release of `RA.Utilities.Yarp.Api.Contracts`, the shared API contract package for the RA.Utilities YARP gateway packages.

### ✨ New Features

* **Route matching contracts**: `RouteMatchBaseContract`, `RouteHeaderBaseContract`, `RouteHeaderUpdateContract`, `RouteQueryParameterBaseContract`, and `RouteQueryParameterUpdateContract`. Matching modes reuse `HeaderMatchMode` and `QueryParameterMatchMode` from `RA.Utilities.Yarp.Entities.Enums`.
* **Destination contracts**: `DestinationBaseContract` and `DestinationMetadataContract`.
* **Session affinity contracts**: `SessionAffinityBaseContract` and `SessionAffinityCookieBaseContract`, covering the policy, affinity key, and cookie settings.
* **Health check contracts**: `HealthCheckBaseContract`, `ActiveHealthCheckBaseContract`, and `PassiveHealthCheckBaseContract`. Policies are initialized from YARP's well-known `HealthCheckConstants`.
* **HTTP client contracts**: `HttpClientBaseContract` and `WebProxyBaseContract`, including TLS, connection, header encoding, and proxy settings.
* **Forwarder contract**: `ForwarderRequestBaseContract` with activity timeout, HTTP version and version policy, and response buffering.

### 📝 Notes

* Properties are nullable unless marked `required`, so a payload can describe only the fields an update changes.
* Requires .NET 10.0, `RA.Utilities.Yarp.Entities`, and `Yarp.ReverseProxy`.
