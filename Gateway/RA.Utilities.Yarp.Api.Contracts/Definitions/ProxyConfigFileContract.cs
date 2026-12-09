namespace RA.Utilities.Yarp.Api.Contracts.Definitions;

/// <summary>
/// Root of a YARP JSON configuration file.
/// See https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/config-files.
/// </summary>
public sealed class ProxyConfigFileContract
{
    /// <summary>
    /// The proxy definitions contained in the file.
    /// </summary>
    public ReverseProxySectionContract? ReverseProxy { get; init; }
}
