using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes a request query parameter to match on.
/// </summary>
public class RouteQueryParameterBaseContract
{
    /// <summary>
    /// Name of the query parameter to match.
    /// This field is required.
    /// </summary>
    public required string Name { get; set; }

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
