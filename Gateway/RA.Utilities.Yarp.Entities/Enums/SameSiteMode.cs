namespace RA.Utilities.Yarp.Entities.Enums;

/// <summary>
/// Specifies when a cookie is sent with requests.
/// </summary>
public enum SameSiteMode
{
    /// <summary>
    /// No value is specified for the SameSite cookie mode.
    /// </summary>
    Unspecified = -1,

    /// <summary>
    /// The cookie will be sent with all requests (see remarks).
    /// </summary>
    None = 0,

    /// <summary>
    /// The cookie will be sent with "same-site" requests, and with "cross-site" top level navigation.
    /// </summary>
    Lax = 1,

    /// <summary>
    /// When the value is Strict the cookie will only be sent along with "same-site" requests.
    /// </summary>
    Strict = 2,
}
