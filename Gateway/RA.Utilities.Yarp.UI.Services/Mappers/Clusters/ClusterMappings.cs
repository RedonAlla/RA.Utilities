using System;
using System.Collections.Generic;
using System.Linq;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Entities;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.UI.Services.Mappers.Clusters;

internal static class ClusterMappings
{
    public static ClusterEntity ToEntity(ClusterContract request)
    {
        var cluster = new ClusterEntity
        {
            Id = Guid.NewGuid(),
            ClusterId = request.ClusterId!,
            LoadBalancingPolicy = request.LoadBalancingPolicy,
        };

        if (request.Metadata is not null)
            cluster.Metadata.AddRange(ToMetadata(cluster.Id, request.Metadata));

        if (request.SessionAffinity is not null)
            cluster.SessionAffinity = ToSessionAffinity(cluster.Id, request.SessionAffinity);

        if (request.HealthCheck is not null)
            cluster.HealthCheck = ToHealthCheck(cluster.Id, request.HealthCheck);

        if (request.HttpClient is not null)
            cluster.HttpClient = ToHttpClient(cluster.Id, request.HttpClient);

        if (request.HttpRequest is not null)
            cluster.HttpRequest = ToHttpRequest(cluster.Id, request.HttpRequest);

        if (request.Destinations is not null)
            cluster.Destinations.AddRange(request.Destinations.Select(destination => ToDestination(cluster.Id, destination)));

        return cluster;
    }

    private static IEnumerable<ClusterMetadataEntity> ToMetadata(Guid clusterId, Dictionary<string, string> metadata) =>
        metadata.Select(pair => new ClusterMetadataEntity
        {
            ClusterId = clusterId,
            Key = pair.Key,
            Value = pair.Value,
        });

    private static SessionAffinityEntity ToSessionAffinity(Guid clusterId, SessionAffinityBaseContract request) => new()
    {
        ClusterId = clusterId,
        Enabled = request.Enabled,
        Policy = request.Policy,
        FailurePolicy = request.FailurePolicy,
        AffinityKeyName = request.AffinityKeyName,
        Cookie = request.Cookie is null ? null : ToCookie(request.Cookie),
    };

    private static SessionAffinityCookieEntity ToCookie(SessionAffinityCookieBaseContract request) => new()
    {
        Path = request.Path,
        Domain = request.Domain,
        HttpOnly = request.HttpOnly,
        SecurePolicy = request.SecurePolicy,
        SameSite = request.SameSite,
        Expiration = request.Expiration,
        MaxAge = request.MaxAge,
        IsEssential = request.IsEssential,
    };

    private static HealthCheckEntity ToHealthCheck(Guid clusterId, HealthCheckBaseContract request) => new()
    {
        ClusterId = clusterId,
        AvailableDestinationsPolicy = request.AvailableDestinationsPolicy,
        Passive = request.Passive is null ? null : ToPassiveHealthCheck(request.Passive),
        Active = request.Active is null ? null : ToActiveHealthCheck(request.Active),
    };

    private static PassiveHealthCheckEntity ToPassiveHealthCheck(PassiveHealthCheckBaseContract request) => new()
    {
        Enabled = request.Enabled,
        Policy = request.Policy,
        ReactivationPeriod = request.ReactivationPeriod,
    };

    private static ActiveHealthCheckEntity ToActiveHealthCheck(ActiveHealthCheckBaseContract request) => new()
    {
        Enabled = request.Enabled,
        Interval = request.Interval,
        Timeout = request.Timeout,
        Policy = request.Policy,
        Path = request.Path,
        Query = request.Query,
    };

    private static HttpClientEntity ToHttpClient(Guid clusterId, HttpClientBaseContract request) => new()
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

    private static WebProxyEntity ToWebProxy(WebProxyBaseContract request) => new()
    {
        Address = request.Address,
        BypassOnLocal = request.BypassOnLocal,
        UseDefaultCredentials = request.UseDefaultCredentials,
    };

    private static ForwarderRequestEntity ToHttpRequest(Guid clusterId, ForwarderRequestBaseContract request) => new()
    {
        ClusterId = clusterId,
        ActivityTimeout = request.ActivityTimeout,
        Version = request.Version?.ToString(),
        VersionPolicy = request.VersionPolicy,
        AllowResponseBuffering = request.AllowResponseBuffering,
    };

    private static DestinationEntity ToDestination(Guid clusterId, DestinationBaseContract request) => new()
    {
        ClusterId = clusterId,
        Name = request.Name,
        Address = request.Address,
        Health = request.Health,
        Metadata = DestinationMetadataMappings.ToEntities(request.Metadata),
        Host = request.Host,
    };

    public static ClusterContract ToContract(ClusterEntity cluster) => new()
    {
        ClusterId = cluster.ClusterId,
        LoadBalancingPolicy = cluster.LoadBalancingPolicy,
        Metadata = cluster.Metadata.Count == 0
            ? null
            : cluster.Metadata.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal),
        SessionAffinity = cluster.SessionAffinity is null ? null : ToSessionAffinity(cluster.SessionAffinity),
        HealthCheck = cluster.HealthCheck is null ? null : ToHealthCheck(cluster.HealthCheck),
        HttpClient = cluster.HttpClient is null ? null : ToHttpClient(cluster.HttpClient),
        HttpRequest = cluster.HttpRequest is null ? null : ToHttpRequest(cluster.HttpRequest),
        Destinations = [..
            cluster.Destinations
                .OrderBy(destination => destination.Name, StringComparer.Ordinal)
                .Select(ToDestination)
        ],
    };

    private static DestinationBaseContract ToDestination(DestinationEntity destination) => new()
    {
        Name = destination.Name,
        Address = destination.Address,
        Health = destination.Health,
        Metadata = DestinationMetadataMappings.ToContract(destination),
        Host = destination.Host,
    };

    private static SessionAffinityBaseContract ToSessionAffinity(SessionAffinityEntity affinity) => new()
    {
        Enabled = affinity.Enabled,
        Policy = affinity.Policy,
        FailurePolicy = affinity.FailurePolicy,
        AffinityKeyName = affinity.AffinityKeyName,
        Cookie = affinity.Cookie is null ? null : ToCookie(affinity.Cookie),
    };

    private static SessionAffinityCookieBaseContract ToCookie(SessionAffinityCookieEntity cookie) => new()
    {
        Path = cookie.Path,
        Domain = cookie.Domain,
        HttpOnly = cookie.HttpOnly,
        SecurePolicy = cookie.SecurePolicy,
        SameSite = cookie.SameSite,
        Expiration = cookie.Expiration,
        MaxAge = cookie.MaxAge,
        IsEssential = cookie.IsEssential,
    };

    private static HealthCheckBaseContract ToHealthCheck(HealthCheckEntity healthCheck) => new()
    {
        AvailableDestinationsPolicy = healthCheck.AvailableDestinationsPolicy
            ?? HealthCheckConstants.AvailableDestinations.HealthyOrPanic,
        Passive = healthCheck.Passive is null ? null : ToPassiveHealthCheck(healthCheck.Passive),
        Active = healthCheck.Active is null ? null : ToActiveHealthCheck(healthCheck.Active),
    };

    private static PassiveHealthCheckBaseContract ToPassiveHealthCheck(PassiveHealthCheckEntity passive) => new()
    {
        Enabled = passive.Enabled,
        Policy = passive.Policy,
        ReactivationPeriod = passive.ReactivationPeriod,
    };

    private static ActiveHealthCheckBaseContract ToActiveHealthCheck(ActiveHealthCheckEntity active) => new()
    {
        Enabled = active.Enabled,
        Interval = active.Interval,
        Timeout = active.Timeout,
        Policy = active.Policy ?? HealthCheckConstants.ActivePolicy.ConsecutiveFailures,
        Path = active.Path,
        Query = active.Query,
    };

    private static HttpClientBaseContract ToHttpClient(HttpClientEntity client) => new()
    {
        SslProtocols = client.SslProtocols,
        DangerousAcceptAnyServerCertificate = client.DangerousAcceptAnyServerCertificate,
        MaxConnectionsPerServer = client.MaxConnectionsPerServer,
        WebProxy = client.WebProxy is null ? null : ToWebProxy(client.WebProxy),
        EnableMultipleHttp2Connections = client.EnableMultipleHttp2Connections,
        RequestHeaderEncoding = client.RequestHeaderEncoding,
        ResponseHeaderEncoding = client.ResponseHeaderEncoding,
    };

    private static WebProxyBaseContract ToWebProxy(WebProxyEntity webProxy) => new()
    {
        Address = webProxy.Address,
        BypassOnLocal = webProxy.BypassOnLocal,
        UseDefaultCredentials = webProxy.UseDefaultCredentials,
    };

    private static ForwarderRequestBaseContract ToHttpRequest(ForwarderRequestEntity request) => new()
    {
        ActivityTimeout = request.ActivityTimeout,
        Version = Version.TryParse(request.Version, out Version? version) ? version : null,
        VersionPolicy = request.VersionPolicy,
        AllowResponseBuffering = request.AllowResponseBuffering,
    };

    public static ClusterEntity ToEntity(ClusterContract request, ClusterEntity cluster)
    {
        cluster.ClusterId = request.ClusterId!;
        cluster.LoadBalancingPolicy = request.LoadBalancingPolicy;
        MetadataMappings.ToEntity(request.Metadata ?? [], cluster);

        cluster.SessionAffinity = request.SessionAffinity is null
            ? null
            : ToSessionAffinity(request.SessionAffinity, cluster.SessionAffinity);

        cluster.HealthCheck = request.HealthCheck is null
            ? null
            : ToHealthCheck(request.HealthCheck, cluster.HealthCheck);

        cluster.HttpClient = request.HttpClient is null
            ? null
            : ToHttpClient(request.HttpClient, cluster.HttpClient);

        cluster.HttpRequest = request.HttpRequest is null
            ? null
            : ToHttpRequest(request.HttpRequest, cluster.HttpRequest);

        ApplyDestinations(cluster, request.Destinations ?? []);

        return cluster;
    }

    private static void ApplyDestinations(ClusterEntity cluster, DestinationBaseContract[] destinations)
    {
        var removed = new List<DestinationEntity>(cluster.Destinations);

        foreach (DestinationBaseContract destination in destinations)
        {
            DestinationEntity? entity = cluster.Destinations.Find(
                existing => string.Equals(existing.Name, destination.Name, StringComparison.Ordinal));

            if (entity is null)
            {
                cluster.Destinations.Add(ToDestination(destination, cluster.Id));
                continue;
            }

            entity.Address = destination.Address;
            entity.Health = destination.Health;
            DestinationMetadataMappings.Apply(destination.Metadata, entity);
            entity.Host = destination.Host;
            removed.Remove(entity);
        }

        foreach (DestinationEntity orphan in removed)
            cluster.Destinations.Remove(orphan);
    }

    private static DestinationEntity ToDestination(DestinationBaseContract request, Guid clusterId) => new()
    {
        ClusterId = clusterId,
        Name = request.Name,
        Address = request.Address,
        Health = request.Health,
        Metadata = DestinationMetadataMappings.ToEntities(request.Metadata),
        Host = request.Host,
    };

    private static SessionAffinityEntity ToSessionAffinity(SessionAffinityBaseContract request, SessionAffinityEntity? affinity)
    {
        affinity ??= new SessionAffinityEntity();
        affinity.Enabled = request.Enabled;
        affinity.Policy = request.Policy;
        affinity.FailurePolicy = request.FailurePolicy;
        affinity.AffinityKeyName = request.AffinityKeyName;
        affinity.Cookie = request.Cookie is null ? null : ToCookie(request.Cookie, affinity.Cookie);
        return affinity;
    }

    private static SessionAffinityCookieEntity ToCookie(SessionAffinityCookieBaseContract request, SessionAffinityCookieEntity? cookie)
    {
        cookie ??= new SessionAffinityCookieEntity();
        cookie.Path = request.Path;
        cookie.Domain = request.Domain;
        cookie.HttpOnly = request.HttpOnly;
        cookie.SecurePolicy = request.SecurePolicy;
        cookie.SameSite = request.SameSite;
        cookie.Expiration = request.Expiration;
        cookie.MaxAge = request.MaxAge;
        cookie.IsEssential = request.IsEssential;
        return cookie;
    }

    private static HealthCheckEntity ToHealthCheck(HealthCheckBaseContract request, HealthCheckEntity? healthCheck)
    {
        healthCheck ??= new HealthCheckEntity();
        healthCheck.AvailableDestinationsPolicy = request.AvailableDestinationsPolicy;
        healthCheck.Passive = request.Passive is null
            ? null
            : ToPassiveHealthCheck(request.Passive, healthCheck.Passive);
        healthCheck.Active = request.Active is null
            ? null
            : ToActiveHealthCheck(request.Active, healthCheck.Active);
        return healthCheck;
    }

    private static PassiveHealthCheckEntity ToPassiveHealthCheck(
        PassiveHealthCheckBaseContract request,
        PassiveHealthCheckEntity? passive)
    {
        passive ??= new PassiveHealthCheckEntity();
        passive.Enabled = request.Enabled;
        passive.Policy = request.Policy;
        passive.ReactivationPeriod = request.ReactivationPeriod;
        return passive;
    }

    private static ActiveHealthCheckEntity ToActiveHealthCheck(ActiveHealthCheckBaseContract request, ActiveHealthCheckEntity? active)
    {
        active ??= new ActiveHealthCheckEntity();
        active.Enabled = request.Enabled;
        active.Interval = request.Interval;
        active.Timeout = request.Timeout;
        active.Policy = request.Policy;
        active.Path = request.Path;
        active.Query = request.Query;
        return active;
    }

    private static HttpClientEntity ToHttpClient(HttpClientBaseContract request, HttpClientEntity? client)
    {
        client ??= new HttpClientEntity();
        client.SslProtocols = request.SslProtocols;
        client.DangerousAcceptAnyServerCertificate = request.DangerousAcceptAnyServerCertificate;
        client.MaxConnectionsPerServer = request.MaxConnectionsPerServer;
        client.EnableMultipleHttp2Connections = request.EnableMultipleHttp2Connections;
        client.RequestHeaderEncoding = request.RequestHeaderEncoding;
        client.ResponseHeaderEncoding = request.ResponseHeaderEncoding;
        client.WebProxy = request.WebProxy is null ? null : ToWebProxy(request.WebProxy, client.WebProxy);
        return client;
    }

    private static WebProxyEntity ToWebProxy(WebProxyBaseContract request, WebProxyEntity? webProxy)
    {
        webProxy ??= new WebProxyEntity();
        webProxy.Address = request.Address;
        webProxy.BypassOnLocal = request.BypassOnLocal;
        webProxy.UseDefaultCredentials = request.UseDefaultCredentials;
        return webProxy;
    }

    private static ForwarderRequestEntity ToHttpRequest(ForwarderRequestBaseContract request, ForwarderRequestEntity? forwarderRequest)
    {
        forwarderRequest ??= new ForwarderRequestEntity();
        forwarderRequest.ActivityTimeout = request.ActivityTimeout;
        forwarderRequest.Version = request.Version?.ToString();
        forwarderRequest.VersionPolicy = request.VersionPolicy;
        forwarderRequest.AllowResponseBuffering = request.AllowResponseBuffering;
        return forwarderRequest;
    }
}