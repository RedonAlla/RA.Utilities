---
title: RA.Utilities.Yarp.Api.Contracts
authors: [RedonAlla]
date: 2026-12-31
---

## Version 10.1.0
![Date Badge](https://img.shields.io/badge/Publish-02%20January%202027-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.1.0-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/10.1.0)

Cluster and route metadata merges now use typed contracts with FluentValidation, including a case-sensitive unique-key rule.

<!-- truncate -->

### ✨ New Features

* **`ClusterMetadataMergeContract`**: describes the metadata entries to add to or update on a cluster through `Entries` (`ClusterMetadataEntryContract[]`).
* **`ClusterMetadataEntryContract`**: a single cluster metadata entry with required `Key` and `Value`.
* **`RouteMetadataMergeContract`**: describes the metadata entries to add to or update on a route through `Entries` (`RouteMetadataEntryContract[]`).
* **`RouteMetadataEntryContract`**: a single route metadata entry with required `Key` and `Value`.
* **Metadata merge validators**: `ClusterMetadataMergeContractValidator` and `RouteMetadataMergeContractValidator` reject a `null` `Entries` collection and duplicate keys (compared case-sensitively, `StringComparer.Ordinal`; failure message `Metadata keys must be unique (case-sensitive).`), and validate each entry through `ClusterMetadataEntryContractValidator` / `RouteMetadataEntryContractValidator` (blank keys and `null` values). All four validators are registered as scoped `IValidator<T>` services.

### 📚 Documentation

* Added `ClusterMetadataMergeContract`, `ClusterMetadataEntryContract`, `RouteMetadataMergeContract`, and `RouteMetadataEntryContract` contract pages, validator rules, and a troubleshooting entry for duplicate metadata keys.

### 📝 Notes

* `AddContractsValidator()` now registers 21 validators (was 17), including `IValidator<ClusterMetadataMergeContract>`, `IValidator<ClusterMetadataEntryContract>`, `IValidator<RouteMetadataMergeContract>`, and `IValidator<RouteMetadataEntryContract>`.

## Version 10.0.1
![Date Badge](https://img.shields.io/badge/Publish-31%20December%202026-lightblue?logo=fastly&logoColor=white)
[![NuGet version](https://img.shields.io/badge/NuGet-10.0.1-blue?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/10.0.1)

The FluentValidation validators are fixed and expanded: cluster and destination uniqueness checks are corrected, rate limiter and output cache policies are verified against their registrations, metadata entries and duplicate match criteria are validated, and the validator rules are documented.

<!-- truncate -->

### 🐛 Bug Fixes

* **Cluster uniqueness**: `ClusterContractValidator` now fails when the cluster ID already exists in `IYarpDataStore.Clusters`; the previous query was inverted and rejected new IDs.
* **Destination uniqueness**: duplicate destination names are compared against the other destinations in the same cluster, case-sensitively, instead of against available-destinations policy names.
* **Destination address**: `DestinationContractValidator` enforces the 5-character minimum (`DestinationConstants.AddressMinLength`); the `Address` and `Health` max-length messages name the correct field.
* **Response header encoding**: `HttpClientValidator<T>` uses `ResponseHeaderEncodingMaxLength` in its max-length message for `ResponseHeaderEncoding`.
* **Route timeout conflict**: `RouteContractValidator` rejects routes that set both `Timeout` and `TimeoutPolicy` with `Route '{RouteId}' cannot specify both Timeout and TimeoutPolicy.` on `Timeout`, matching YARP's configuration rule.
* **Destination host**: `DestinationContractValidator` validates `DestinationBaseContract.Host` as a host name with an optional port (for example `orders.internal`, `orders.internal:8080`, or `[::1]:8080`) instead of requiring an absolute HTTP URI.
* **Session affinity**: `SessionAffinityContractValidator` accepts unset (`null`) cookie `Expiration` and `MaxAge` durations while rejecting non-positive values, and both session affinity validators enforce a **3**-character minimum for `AffinityKeyName` (was 1).

### ✨ New Features

* **Policy registration checks**: `RouteContractValidator` validates `RateLimiterPolicy` and `OutputCachePolicy` against `RateLimiterOptions` and `OutputCacheOptions`, including reserved `default`/`disable` rate limiter names and each middleware's case-sensitivity rules.
* **Query parameter collections**: `RouteQueryParametersUpdateValidator` validates `RouteQueryParameterBaseContract[]` and rejects duplicate names case-insensitively. `AddContractsValidator()` now registers 17 validators (was 16).
* **Duplicate match criteria**: `RouteMatchValidator` rejects duplicate header and query parameter names within a single match, case-insensitively.
* **Metadata validation**: cluster, destination, and route metadata dictionaries reject blank keys and `null` values through the new `MustBeValidMetadata` rule.

### 📚 Documentation

* [Extensions](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Extensions/): `AddContractsValidator()` reference, the 17 registered validators, and the services each requires.
* [Validators](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Validators/): folder overview plus Cluster, Route, Common, and Extensions pages with every rule, message, and dependency.
* [Contracts](/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/Contracts/): complete contract reference covering the Base, Cluster, Route, Definitions, and Topology namespaces, with properties and validation rules for every contract and updated base contract rules.
* Updated validator and contract pages for destination host-header validation, session affinity key bounds, timeout mutual exclusion, and `null` import entries.

### 📝 Notes

* **Dependency update**: `RouteContractValidator` now requires `IOptionsMonitor<RateLimiterOptions>` and `IOptionsMonitor<OutputCacheOptions>`; register `AddRateLimiter()` and `AddOutputCache()` in the host.
* Requires .NET 10.0, `RA.Utilities.Yarp.Entities` 10.0.2, `Yarp.ReverseProxy`, and `FluentValidation`.

## Version 10.0.0

Initial release of `RA.Utilities.Yarp.Api.Contracts`, the shared API contract package for the RA.Utilities YARP gateway packages.

### ✨ New Features

* **Route matching contracts**: `RouteMatchBaseContract`, `RouteHeaderBaseContract`, `RouteHeaderUpdateContract`, `RouteQueryParameterBaseContract`, and `RouteQueryParameterUpdateContract`.
* **Destination contracts**: `DestinationBaseContract` and `DestinationMetadataContract`.
* **Session affinity contracts**: `SessionAffinityBaseContract` and `SessionAffinityCookieBaseContract`.
* **Health check contracts**: `HealthCheckBaseContract`, `ActiveHealthCheckBaseContract`, and `PassiveHealthCheckBaseContract`.
* **HTTP client and forwarder contracts**: `HttpClientBaseContract`, `WebProxyBaseContract`, and `ForwarderRequestBaseContract`.
