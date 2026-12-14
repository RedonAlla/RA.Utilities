# RA.Utilities.Yarp.UI.Blazor

[![NuGet version](https://img.shields.io/nuget/v/RA.Utilities.Yarp.UI.Blazor.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Blazor/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/RA.Utilities.Yarp.UI.Blazor.svg?logo=nuget)](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Blazor/)
[![GitHub license](https://img.shields.io/github/license/RedonAlla/RA.Utilities?logo=googledocs&logoColor=fff)](https://github.com/RedonAlla/RA.Utilities?tab=MIT-1-ov-file)

Provides Blazor components for the **RA.Utilities YARP** (Yet Another Reverse Proxy) **gateway administration UI**.
The components build on the typed services from
[RA.Utilities.Yarp.UI.Services](https://www.nuget.org/packages/RA.Utilities.Yarp.UI.Services/) for clusters, routes,
definitions, and topology.

> This package is currently a scaffold. It has no public components yet.

## Getting started

You can install the package via the .NET CLI:

```bash
dotnet add package RA.Utilities.Yarp.UI.Blazor
dotnet add package RA.Utilities.Yarp.UI.Services
dotnet add package RA.Utilities.Yarp.EfSqlite # or your own IYarpDataStore implementation
```

Or through the NuGet Package Manager in Visual Studio.

Requires **.NET 10.0** and a Blazor host.
