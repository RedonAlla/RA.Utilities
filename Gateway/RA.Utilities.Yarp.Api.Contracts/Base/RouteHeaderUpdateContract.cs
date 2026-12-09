using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes the replacement criteria of an existing request header match.
/// </summary>
public class RouteHeaderUpdateContract
{
    /// <summary>
    /// The header values to match. Ignored for the <see cref="HeaderMatchMode.Exists"/>
    /// and <see cref="HeaderMatchMode.NotExists"/> modes.
    /// </summary>
    public string[]? Values { get; set; }

    /// <summary>
    /// How to match the header values. Defaults to <see cref="HeaderMatchMode.ExactHeader"/>.
    /// </summary>
    public HeaderMatchMode? Mode { get; set; }

    /// <summary>
    /// Whether the match should be case-sensitive.
    /// </summary>
    public bool? IsCaseSensitive { get; set; }
}
