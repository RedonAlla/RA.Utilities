using System;
using System.Collections.Generic;
using RA.Utilities.Yarp.Api.Contracts.Base;

namespace RA.Utilities.Yarp.Api.Contracts.Route;

/// <summary>
/// Describes a route that matches incoming requests based on the <see cref="Match"/> criteria
/// and proxies matching requests to the cluster identified by <see cref="ClusterId"/>.
/// </summary>
public sealed class RouteContract
{
    /// <summary>
    /// Globally unique identifier of the route.
    /// This field is required.
    /// </summary>
    public string? RouteId { get; init; }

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
    /// Timeout granularity is limited to milliseconds.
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
    /// Parameters used to transform the request and response. See
    /// <see cref="Yarp.ReverseProxy.Transforms.Builder.ITransformBuilder"/>.
    /// </summary>
    public Dictionary<string, string>[]? Transforms { get; init; }
}
