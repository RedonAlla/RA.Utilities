using System;
using System.Collections.Generic;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Describes the matching criteria for a route.
/// </summary>
public sealed class RouteMatchEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique identifier for the parent route.
    /// </summary>
    public Guid RouteId { get; set; }

    /// <summary>
    /// Only match requests that use these optional HTTP methods. E.g. GET, POST.
    /// </summary>
    public List<string>? Methods { get; set; }

    /// <summary>
    /// Only match requests with the given Host header.
    /// Supports wildcards and ports. For unicode host names, do not use punycode.
    /// </summary>
    public List<RouteHostEntity> Hosts { get; set; } = [];

    /// <summary>
    /// Only match requests with the given Path pattern.
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// Only match requests that contain all of these query parameters.
    /// </summary>
    public List<RouteQueryParameterEntity> QueryParameters { get; set; } = [];

    /// <summary>
    /// Only match requests that contain all of these headers.
    /// </summary>
    public List<RouteHeaderEntity> Headers { get; set; } = [];

    /// <summary>
    /// Parent route.
    /// </summary>
    public RouteEntity? Route { get; set; }
}
