
using System;
using System.Collections.Generic;
using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Route criteria for a query parameter that must be present on the incoming request.
/// </summary>
public sealed class RouteQueryParameterEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the parent route match criteria.
    /// </summary>
    public Guid RouteMatchId { get; set; }

    /// <summary>
    /// Name of the query parameter to look for.
    /// This field is case insensitive and required.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// A collection of acceptable query parameter values used during routing.
    /// </summary>
    public List<string>? Values { get; set; }

    /// <summary>
    /// Specifies how query parameter values should be compared (e.g. exact matches Vs. contains).
    /// Defaults to <see cref="QueryParameterMatchMode.Exact"/>.
    /// </summary>
    public QueryParameterMatchMode Mode { get; set; } = QueryParameterMatchMode.Exact;

    /// <summary>
    /// Specifies whether query parameter value comparisons should ignore case.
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
