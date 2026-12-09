namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Describes the matching criteria for a route.
/// </summary>
public class RouteMatchBaseContract
{
    /// <summary>
    /// Only match requests that use these optional HTTP methods. E.g. GET, POST.
    /// </summary>
    public string[]? Methods { get; set; }

    /// <summary>
    /// Only match requests with the given Host header.
    /// Supports wildcards and ports. For unicode host names, do not use punycode.
    /// </summary>
    public string[]? Hosts { get; set; }

    /// <summary>
    /// Only match requests with the given Path pattern.
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// Only match requests that contain all of these query parameters.
    /// </summary>
    public RouteQueryParameterBaseContract[]? QueryParameters { get; set; }

    /// <summary>
    /// Only match requests that contain all of these headers.
    /// </summary>
    public RouteHeaderBaseContract[]? Headers { get; set; }
}
