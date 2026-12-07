using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;

namespace RA.Utilities.Yarp.Persistence.Mapper;

internal static class ClusterMapper
{
    public static ClusterConfig ToClusterConfig(ClusterEntity cluster)
    {
        return new()
        {
            ClusterId = cluster.ClusterId,
            LoadBalancingPolicy = cluster.LoadBalancingPolicy,
            SessionAffinity = ToSessionAffinityConfig(cluster.SessionAffinity),
            HealthCheck = ToHealthCheckConfig(cluster.HealthCheck),
            HttpClient = ToHttpClientConfig(cluster.HttpClient),
            HttpRequest = ToForwarderRequestConfig(cluster.HttpRequest),
            Metadata = cluster.Metadata.Count == 0
            ? null
            : cluster.Metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal),
            Destinations = cluster.Destinations.ToDictionary(
            d => d.Id.ToString(),
            d => new DestinationConfig
            {
                Address = d.Address,
                Health = d.Health,
                Metadata = d.Metadata.Count == 0
                    ? null
                    : d.Metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal),
                Host = d.Host,
            }),
        };
    }

    private static SessionAffinityConfig? ToSessionAffinityConfig(SessionAffinityEntity? affinity)
    {
        return affinity is null
        ? null
        : new SessionAffinityConfig
        {
            Enabled = affinity.Enabled,
            Policy = affinity.Policy,
            FailurePolicy = affinity.FailurePolicy,
            AffinityKeyName = affinity.AffinityKeyName,
            Cookie = ToSessionAffinityCookieConfig(affinity.Cookie),
        };
    }

    private static SessionAffinityCookieConfig? ToSessionAffinityCookieConfig(SessionAffinityCookieEntity? cookie)
    {
        return cookie is null ? null : new SessionAffinityCookieConfig
        {
            Path = cookie.Path,
            Domain = cookie.Domain,
            HttpOnly = cookie.HttpOnly,
            SecurePolicy = ToCookieSecurePolicy(cookie.SecurePolicy),
            SameSite = ToSameSiteMode(cookie.SameSite),
            Expiration = cookie.Expiration,
            MaxAge = cookie.MaxAge,
            IsEssential = cookie.IsEssential,
        };
    }

    private static CookieSecurePolicy? ToCookieSecurePolicy(Entities.Enums.CookieSecurePolicy? policy)
    {
        return policy switch
        {
            null => null,
            Entities.Enums.CookieSecurePolicy.None => CookieSecurePolicy.None,
            Entities.Enums.CookieSecurePolicy.SameAsRequest => CookieSecurePolicy.SameAsRequest,
            Entities.Enums.CookieSecurePolicy.Always => CookieSecurePolicy.Always,
            _ => throw new ArgumentOutOfRangeException(nameof(policy), policy, "Unknown cookie secure policy."),
        };
    }

    private static SameSiteMode? ToSameSiteMode(Entities.Enums.SameSiteMode? mode)
    {
        return mode switch
        {
            null => null,
            Entities.Enums.SameSiteMode.Unspecified => SameSiteMode.Unspecified,
            Entities.Enums.SameSiteMode.None => SameSiteMode.None,
            Entities.Enums.SameSiteMode.Lax => SameSiteMode.Lax,
            Entities.Enums.SameSiteMode.Strict => SameSiteMode.Strict,
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown same site mode."),
        };
    }

    private static HealthCheckConfig? ToHealthCheckConfig(HealthCheckEntity? healthCheck)
    {
        return healthCheck is null ? null : new HealthCheckConfig
        {
            Passive = ToPassiveHealthCheckConfig(healthCheck.Passive),
            Active = ToActiveHealthCheckConfig(healthCheck.Active),
            AvailableDestinationsPolicy = healthCheck.AvailableDestinationsPolicy,
        };
    }

    private static PassiveHealthCheckConfig? ToPassiveHealthCheckConfig(PassiveHealthCheckEntity? passive)
    {
        return passive is null ? null : new PassiveHealthCheckConfig
        {
            Enabled = passive.Enabled,
            Policy = passive.Policy,
            ReactivationPeriod = passive.ReactivationPeriod,
        };
    }

    private static ActiveHealthCheckConfig? ToActiveHealthCheckConfig(ActiveHealthCheckEntity? active)
    {
        return active is null ? null : new ActiveHealthCheckConfig
        {
            Enabled = active.Enabled,
            Interval = active.Interval,
            Timeout = active.Timeout,
            Policy = active.Policy,
            Path = active.Path,
            Query = active.Query,
        };
    }

    private static HttpClientConfig? ToHttpClientConfig(HttpClientEntity? client)
    {
        return client is null ? null : new HttpClientConfig
        {
            SslProtocols = client.SslProtocols,
            DangerousAcceptAnyServerCertificate = client.DangerousAcceptAnyServerCertificate,
            MaxConnectionsPerServer = client.MaxConnectionsPerServer,
            EnableMultipleHttp2Connections = client.EnableMultipleHttp2Connections,
            RequestHeaderEncoding = client.RequestHeaderEncoding,
            ResponseHeaderEncoding = client.ResponseHeaderEncoding,
            WebProxy = ToWebProxyConfig(client.WebProxy),
        };
    }

    private static WebProxyConfig? ToWebProxyConfig(WebProxyEntity? webProxy)
    {
        if (webProxy is null)
            return null;

        Uri.TryCreate(webProxy.Address, UriKind.Absolute, out Uri? address);

        return new WebProxyConfig
        {
            Address = address,
            BypassOnLocal = webProxy.BypassOnLocal,
            UseDefaultCredentials = webProxy.UseDefaultCredentials,
        };
    }

    private static ForwarderRequestConfig? ToForwarderRequestConfig(ForwarderRequestEntity? request)
    {
        if (request is null)
            return null;

        _ = Version.TryParse(request.Version, out Version? version);

        return new ForwarderRequestConfig
        {
            ActivityTimeout = request.ActivityTimeout,
            Version = version,
            VersionPolicy = request.VersionPolicy,
            AllowResponseBuffering = request.AllowResponseBuffering,
        };
    }
}
