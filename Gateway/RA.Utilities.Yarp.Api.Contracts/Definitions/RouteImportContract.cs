using System;
using System.Collections.Generic;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// A route entry of a YARP JSON configuration file.
/// The RouteId is the key of the 'Routes' map, so it is not part of this contract.
/// </summary>
public sealed class RouteImportContract
{
    /// <summary>
    /// Parameters used to match requests.
    /// This field is required.
    /// </summary>
    public RouteMatchBaseContract? Match { get; init; }

    /// <summary>
    /// Optionally, an order value for this route.
    /// Routes with lower numbers take precedence over higher numbers.
    /// </summary>
    public int? Order { get; init; }

    /// <summary>
    /// The ClusterId of the cluster that requests matching this route are proxied to.
    /// </summary>
    public string? ClusterId { get; init; }

    /// <summary>
    /// The name of the AuthorizationPolicy to apply to this route.
    /// </summary>
    public string? AuthorizationPolicy { get; init; }

    /// <summary>
    /// The name of the RateLimiterPolicy to apply to this route.
    /// </summary>
    public string? RateLimiterPolicy { get; init; }

    /// <summary>
    /// The name of the OutputCachePolicy to apply to this route.
    /// </summary>
    public string? OutputCachePolicy { get; init; }

    /// <summary>
    /// The name of the TimeoutPolicy to apply to this route.
    /// Setting both Timeout and TimeoutPolicy is an error.
    /// </summary>
    public string? TimeoutPolicy { get; init; }

    /// <summary>
    /// The Timeout to apply to this route. This overrides any system defaults.
    /// Setting both Timeout and TimeoutPolicy is an error.
    /// </summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>
    /// The name of the CorsPolicy to apply to this route.
    /// </summary>
    public string? CorsPolicy { get; init; }

    /// <summary>
    /// An optional override for how large request bodies can be in bytes.
    /// Set to '-1' to disable the limit for this route.
    /// </summary>
    public long? MaxRequestBodySize { get; init; }

    /// <summary>
    /// Arbitrary key-value pairs that further describe this route.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; init; }

    /// <summary>
    /// Parameters used to transform the request and response.
    /// </summary>
    public Dictionary<string, string>[]? Transforms { get; init; }
}
