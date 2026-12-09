# RA.Utilities.Yarp.Api.Contracts

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.Api.Contracts.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.Api.Contracts.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.Api.Contracts/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Shared API contracts for the **RA.Utilities YARP** (Yet Another Reverse Proxy) gateway packages. The package defines the request and response models exchanged through the gateway administration API, so the gateway and its clients compile against the same strongly typed contract instead of duplicating DTOs.

The `RA.Utilities.Yarp.Api.Contracts.Base` namespace ships strongly typed models for route matching (`RouteMatchBaseContract`, header and query parameter base/update contracts), destinations and metadata, session affinity and its cookie, health checks (aggregate, active, passive), the HTTP client and web proxy, and forwarder request settings. Properties are nullable unless marked `required`, so a payload can describe only what an update changes; matching modes reuse the `RA.Utilities.Yarp.Entities.Enums` types, and health check policies keep YARP's defaults.

Requires **.NET 10.0**, `RA.Utilities.Yarp.Entities`, and `Yarp.ReverseProxy`.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.Api.Contracts
```

Or through the NuGet Package Manager in Visual Studio.

## 📚 Documentation

Full documentation is available on the [docs site](https://redonalla.github.io/RA.Utilities/nuget-packages/Gateway/RA.Utilities.Yarp.Api.Contracts/).
