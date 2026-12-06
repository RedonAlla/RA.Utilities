namespace RA.Utilities.Yarp.Entities.Enums;

/// <summary>
/// How to match query parameter values.
/// </summary>
public enum QueryParameterMatchMode
{
    /// <summary>
    /// The query string must match in its entirety, subject to case sensitivity settings.
    /// Only a single query parameter name is supported.
    /// </summary>
    Exact,

    /// <summary>
    /// The query string key must be present and the substring must match for each value,
    /// subject to case sensitivity settings.
    /// </summary>
    Contains,

    /// <summary>
    /// The query string key must be present and the value must not match any of the values,
    /// subject to case sensitivity settings.
    /// </summary>
    NotContains,

    /// <summary>
    /// The query string key must be present and the prefix must match for each value,
    /// subject to case sensitivity settings.
    /// </summary>
    Prefix,

    /// <summary>
    /// The query string key must exist and contain any non-empty value.
    /// </summary>
    Exists,
}
