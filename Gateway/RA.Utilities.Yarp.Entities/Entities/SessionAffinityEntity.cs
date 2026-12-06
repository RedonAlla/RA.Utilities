using System;

namespace RA.Utilities.Yarp.Entities;

/// <summary>
/// Session affinity options.
/// </summary>
public sealed class SessionAffinityEntity
{
    /// <summary>
    /// Unique identifier for record in database. 
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier for the parent cluster.
    /// </summary>
    public Guid ClusterId { get; set; }

    /// <summary>
    /// Indicates whether session affinity is enabled.
    /// </summary>
    public bool? Enabled { get; set; }

    /// <summary>
    /// The session affinity policy to use.
    /// </summary>
    public string? Policy { get; set; }

    /// <summary>
    /// Strategy for handling a missing destination for an affinitized request.
    /// </summary>
    public string? FailurePolicy { get; set; }

    /// <summary>
    /// Identifies the name of the field where the affinity value is stored.
    /// For the cookie affinity policy this will be the cookie name.
    /// For the header affinity policy this will be the header name.
    /// This value should be unique across clusters to avoid affinity conflicts.
    /// https://github.com/dotnet/yarp/issues/976
    /// This field is required.
    /// </summary>
    public string AffinityKeyName { get; set; } = string.Empty;

    /// <summary>
    /// Configuration of a cookie storing the session affinity key in case
    /// the <see cref="Policy"/> is set to 'Cookie'.
    /// </summary>
    public SessionAffinityCookieEntity? Cookie { get; set; }

    /// <summary>
    /// Parent cluster.
    /// </summary>
    public ClusterEntity? Cluster { get; set; }
}
