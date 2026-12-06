using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Route criteria for a Host header that the incoming request must match.
/// </summary>
public sealed class RouteHostEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key for the parent route match criteria.
    /// </summary>
    public Guid RouteMatchId { get; set; }

    /// <summary>
    /// Only match requests with the given Host header.
    /// Supports wildcards and ports. For unicode host names, do not use punycode.
    /// </summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// Parent route match criteria.
    /// </summary>
    public RouteMatchEntity? RouteMatch { get; set; }
}
