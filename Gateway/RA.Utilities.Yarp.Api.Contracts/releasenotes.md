# Release Notes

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
