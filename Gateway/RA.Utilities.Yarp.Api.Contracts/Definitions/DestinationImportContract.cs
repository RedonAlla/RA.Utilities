using System.Collections.Generic;

namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// A destination entry of a YARP JSON configuration file.
/// The destination name is the key of the 'Destinations' map, so it is not part of this contract.
/// </summary>
public sealed class DestinationImportContract
{
    /// <summary>
    /// Address of this destination. E.g. <c>https://127.0.0.1:123/abcd1234/</c>.
    /// This field is required.
    /// </summary>
    public string? Address { get; init; }

    /// <summary>
    /// Endpoint accepting active health check probes. E.g. <c>http://127.0.0.1:1234/</c>.
    /// </summary>
    public string? Health { get; init; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this destination.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; init; }

    /// <summary>
    /// Host header value to pass to this destination.
    /// </summary>
    public string? Host { get; init; }
}
