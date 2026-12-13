using System;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class HttpRequestMappings
{
    public static ForwarderRequestEntity ToEntity(ForwarderRequestBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        ActivityTimeout = request.ActivityTimeout,
        Version = request.Version?.ToString(),
        VersionPolicy = request.VersionPolicy,
        AllowResponseBuffering = request.AllowResponseBuffering,
    };

    public static ForwarderRequestBaseContract ToContract(ForwarderRequestEntity request) => new()
    {
        ActivityTimeout = request.ActivityTimeout,
        Version = Version.TryParse(request.Version, out Version? version) ? version : null,
        VersionPolicy = request.VersionPolicy,
        AllowResponseBuffering = request.AllowResponseBuffering,
    };

    public static ForwarderRequestEntity ToEntity(ForwarderRequestBaseContract request, ForwarderRequestEntity forwarderRequest)
    {
        forwarderRequest.ActivityTimeout = request.ActivityTimeout;
        forwarderRequest.Version = request.Version?.ToString();
        forwarderRequest.VersionPolicy = request.VersionPolicy;
        forwarderRequest.AllowResponseBuffering = request.AllowResponseBuffering;

        return forwarderRequest;
    }
}
