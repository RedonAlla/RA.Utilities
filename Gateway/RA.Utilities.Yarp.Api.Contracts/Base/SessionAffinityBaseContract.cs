namespace RA.Utilities.Yarp.Api.Contracts.Base;

/// <summary>
/// Session affinity options.
/// </summary>
public class SessionAffinityBaseContract
{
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
    public required string AffinityKeyName { get; set; }

    /// <summary>
    /// Configuration of a cookie storing the session affinity key in case
    /// the <see cref="Policy"/> is set to 'Cookie'.
    /// </summary>
    public SessionAffinityCookieBaseContract? Cookie { get; set; }
}