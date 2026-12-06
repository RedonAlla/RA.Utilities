namespace RA.Utilities.Yarp.Entities.Enums;

/// <summary>
/// How to match header values.
/// </summary>
public enum HeaderMatchMode
{
    /// <summary>
    /// Any header with the given name must match in its entirety, subject to case sensitivity settings.
    /// </summary>
    ExactHeader,

    /// <summary>
    /// Any header with the given name must match by prefix, subject to case sensitivity settings.
    /// </summary>
    HeaderPrefix,

    /// <summary>
    /// Any header with the given name must contain any of the match values, subject to case sensitivity settings.
    /// </summary>
    Contains,

    /// <summary>
    /// None of the headers with the given name may contain any of the match values,
    /// subject to case sensitivity settings.
    /// </summary>
    NotContains,

    /// <summary>
    /// The header must exist and contain any non-empty value.
    /// </summary>
    Exists,

    /// <summary>
    /// The header must not exist.
    /// </summary>
    NotExists,
}
