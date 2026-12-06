using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Config used to construct <seealso cref="System.Net.WebProxy"/> instance.
/// </summary>
public sealed class WebProxyEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Unique identifier of the parent HTTP client configuration.
    /// </summary>
    public Guid HttpClientId { get; set; }

    /// <summary>
    /// The URI of the proxy server.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// true to bypass the proxy for local addresses; otherwise, false.
    /// If null, default value will be used: false
    /// </summary>
    public bool? BypassOnLocal { get; set; }

    /// <summary>
    /// Controls whether the <seealso cref="System.Net.CredentialCache.DefaultCredentials"/> are sent with requests.
    /// If null, default value will be used: false
    /// </summary>
    public bool? UseDefaultCredentials { get; set; }

    /// <summary>
    /// Parent HTTP client config.
    /// </summary>
    public HttpClientEntity? HttpClient { get; set; }
}
