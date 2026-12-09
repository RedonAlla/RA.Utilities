using System.Collections.Generic;

namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes a destination of a cluster.
/// </summary>
public class DestinationBaseContract
{
    /// <summary>
    /// The Id for this route. This needs to be globally unique.
    /// This field is required.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Address of this destination. E.g. <c>https://127.0.0.1:123/abcd1234/</c>.
    /// This field is required.
    /// </summary>
    public required string Address { get; set; } = string.Empty;

    /// <summary>
    /// Endpoint accepting active health check probes. E.g. <c>http://127.0.0.1:1234/</c>.
    /// </summary>
    public string? Health { get; set; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this destination.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>
    /// Host header value to pass to this destination.
    /// Used as a fallback if a host is not already specified by request transforms.
    /// </summary>
    public string? Host { get; set; }
}