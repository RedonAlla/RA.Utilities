using System;
using System.Net.Http;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Config for <see cref="IHttpForwarder.SendAsync(HttpContext, string, HttpMessageInvoker, ForwarderRequestConfig, HttpTransformer, CancellationToken)"/>
/// </summary>
public sealed class ForwarderRequestEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the parent cluster.
    /// </summary>
    public Guid ClusterId { get; set; }

    /// <summary>
    /// How long a request is allowed to remain idle between any operation completing, after which it will be canceled.
    /// The default is 100 seconds. The timeout will reset when response headers are received or after successfully reading or
    /// writing any request, response, or streaming data like gRPC or WebSockets. TCP keep-alive packets and HTTP/2 protocol pings will
    /// not reset the timeout, but WebSocket pings will.
    /// </summary>
    public TimeSpan? ActivityTimeout { get; set; }

    /// <summary>
    /// Preferred version of the outgoing request.
    /// The default is HTTP/2.
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// The policy applied to version selection, e.g. whether to prefer downgrades, upgrades or
    /// request an exact version. The default is `RequestVersionOrLower`.
    /// </summary>
    public HttpVersionPolicy? VersionPolicy { get; set; }

    /// <summary>
    /// Allows to use write buffering when sending a response back to the client,
    /// if the server hosting YARP (e.g. IIS) supports it.
    /// NOTE: enabling it can break SSE (server side event) scenarios.
    /// </summary>
    public bool? AllowResponseBuffering { get; set; }

    /// <summary>
    /// Parent cluster.
    /// </summary>
    public ClusterEntity? Cluster { get; set; }
}
