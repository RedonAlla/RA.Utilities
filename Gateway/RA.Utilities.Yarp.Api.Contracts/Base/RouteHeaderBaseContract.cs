using RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes a request header to match on.
/// </summary>
public class RouteHeaderBaseContract
{
    /// <summary>
    /// Name of the header to match.
    /// This field is required.
    /// </summary>
    public required string Name { get; set; }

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
