using System;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class HttpClientMappings
{
    public static HttpClientEntity ToEntity(HttpClientBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        SslProtocols = request.SslProtocols,
        DangerousAcceptAnyServerCertificate = request.DangerousAcceptAnyServerCertificate,
        MaxConnectionsPerServer = request.MaxConnectionsPerServer,
        EnableMultipleHttp2Connections = request.EnableMultipleHttp2Connections,
        RequestHeaderEncoding = request.RequestHeaderEncoding,
        ResponseHeaderEncoding = request.ResponseHeaderEncoding,
        WebProxy = request.WebProxy is null ? null : ToWebProxy(request.WebProxy),
    };

    public static HttpClientEntity ToEntity(HttpClientBaseContract request, HttpClientEntity httpClient)
    {
        httpClient.SslProtocols = request.SslProtocols;
        httpClient.DangerousAcceptAnyServerCertificate = request.DangerousAcceptAnyServerCertificate;
        httpClient.MaxConnectionsPerServer = request.MaxConnectionsPerServer;
        httpClient.EnableMultipleHttp2Connections = request.EnableMultipleHttp2Connections;
        httpClient.RequestHeaderEncoding = request.RequestHeaderEncoding;
        httpClient.ResponseHeaderEncoding = request.ResponseHeaderEncoding;
        httpClient.WebProxy = request.WebProxy is null
            ? null
            : ToWebProxy(request.WebProxy);

        return httpClient;
    }

    public static WebProxyEntity ToWebProxy(WebProxyBaseContract request) => new()
    {
        Address = request.Address,
        BypassOnLocal = request.BypassOnLocal,
        UseDefaultCredentials = request.UseDefaultCredentials,
    };

    public static HttpClientBaseContract ToContract(HttpClientEntity httpClient) => new()
    {
        SslProtocols = httpClient.SslProtocols,
        DangerousAcceptAnyServerCertificate = httpClient.DangerousAcceptAnyServerCertificate,
        MaxConnectionsPerServer = httpClient.MaxConnectionsPerServer,
        EnableMultipleHttp2Connections = httpClient.EnableMultipleHttp2Connections,
        RequestHeaderEncoding = httpClient.RequestHeaderEncoding,
        ResponseHeaderEncoding = httpClient.ResponseHeaderEncoding,
        WebProxy = httpClient.WebProxy is null ? null : ToWebProxy(httpClient.WebProxy),
    };

    private static WebProxyBaseContract ToWebProxy(WebProxyEntity webProxy) => new()
    {
        Address = webProxy.Address,
        BypassOnLocal = webProxy.BypassOnLocal,
        UseDefaultCredentials = webProxy.UseDefaultCredentials,
    };
}