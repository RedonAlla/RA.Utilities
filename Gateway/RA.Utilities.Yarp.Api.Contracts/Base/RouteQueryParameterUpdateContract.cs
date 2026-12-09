using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes the replacement criteria of an existing request query parameter match.
/// </summary>
public class RouteQueryParameterUpdateContract
{
    /// <summary>
    /// The query parameter values to match. Ignored for the <see cref="QueryParameterMatchMode.Exists"/> mode.
    /// </summary>
    public string[]? Values { get; set; }

    /// <summary>
    /// How to match the query parameter values. Defaults to <see cref="QueryParameterMatchMode.Exact"/>.
    /// </summary>
    public QueryParameterMatchMode? Mode { get; set; }

    /// <summary>
    /// Whether the match should be case-sensitive.
    /// </summary>
    public bool? IsCaseSensitive { get; set; }
}
