using System;
using System.Collections.Generic;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Route criteria for a header that must be present on the incoming request.
/// </summary>
public sealed class RouteHeaderEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier for the parent route match criteria.
    /// </summary>
    public Guid RouteMatchId { get; set; }

    /// <summary>
    /// Name of the header to look for.
    /// This field is case insensitive and required.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// A collection of acceptable header values used during routing. Only one value must match.
    /// The list must not be empty unless using <see cref="HeaderMatchMode.Exists"/> or <see cref="HeaderMatchMode.NotExists"/>.
    /// </summary>
    public List<string>? Values { get; set; }

    /// <summary>
    /// Specifies how header values should be compared (e.g. exact matches Vs. by prefix).
    /// Defaults to <see cref="HeaderMatchMode.ExactHeader"/>.
    /// </summary>
    public HeaderMatchMode Mode { get; set; } = HeaderMatchMode.ExactHeader;

    /// <summary>
    /// Specifies whether header value comparisons should ignore case.
    /// When <c>true</c>, <see cref="StringComparison.Ordinal" /> is used.
    /// When <c>false</c>, <see cref="StringComparison.OrdinalIgnoreCase" /> is used.
    /// Defaults to <c>false</c>.
    /// </summary>
    public bool IsCaseSensitive { get; set; }

    /// <summary>
    /// Parent route match criteria.
    /// </summary>
    public RouteMatchEntity? RouteMatch { get; set; }
}
