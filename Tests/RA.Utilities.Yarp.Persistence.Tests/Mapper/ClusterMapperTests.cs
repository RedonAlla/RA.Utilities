using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Persistence.Mapper;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Forwarder;
using EntitiesEnums = RA.Utilities.Yarp.Entities.Enums;

namespace RA.Utilities.Yarp.Persistence.Tests.Mapper;

/// <summary>
/// Tests for <see cref="ClusterMapper"/>.
/// </summary>
public sealed class ClusterMapperTests
{
    /// <summary>
    /// Verifies that every cluster section is mapped to its YARP equivalent.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldMapEverySection()
    {
        ClusterEntity cluster = CreateFullCluster();
        DestinationEntity destination = cluster.Destinations[0];

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.ClusterId.Should().Be("cluster-1");
        config.LoadBalancingPolicy.Should().Be("RoundRobin");

        config.Metadata.Should().NotBeNull();
        config.Metadata["team"].Should().Be("checkout");

        config.Destinations.Should().NotBeNull();
        IReadOnlyDictionary<string, DestinationConfig> destinations = config.Destinations;
        string destinationKey = destination.Id.ToString();
        destinations.Should().ContainKey(destinationKey);
        DestinationConfig destinationConfig = destinations[destinationKey];
        destinationConfig.Address.Should().Be("https://destination-1.example.com/");
        destinationConfig.Health.Should().Be("https://destination-1.example.com/health");
        destinationConfig.Host.Should().Be("destination.internal");
        destinationConfig.Metadata.Should().NotBeNull();
        destinationConfig.Metadata["weight"].Should().Be("2");

        SessionAffinityConfig sessionAffinity = config.SessionAffinity!;
        sessionAffinity.Enabled.Should().BeTrue();
        sessionAffinity.Policy.Should().Be("Cookie");
        sessionAffinity.FailurePolicy.Should().Be("Redistribute");
        sessionAffinity.AffinityKeyName.Should().Be("affinity");

        SessionAffinityCookieConfig cookie = sessionAffinity.Cookie!;
        cookie.Path.Should().Be("/");
        cookie.Domain.Should().Be("example.com");
        cookie.HttpOnly.Should().BeTrue();
        cookie.SecurePolicy.Should().Be(CookieSecurePolicy.Always);
        cookie.SameSite.Should().Be(SameSiteMode.Lax);
        cookie.Expiration.Should().Be(TimeSpan.FromMinutes(5));
        cookie.MaxAge.Should().Be(TimeSpan.FromMinutes(10));
        cookie.IsEssential.Should().BeTrue();

        HealthCheckConfig healthCheck = config.HealthCheck!;
        healthCheck.AvailableDestinationsPolicy.Should().Be("HealthyAndUnknown");

        PassiveHealthCheckConfig passive = healthCheck.Passive!;
        passive.Enabled.Should().BeTrue();
        passive.Policy.Should().Be("TransportFailureRate");
        passive.ReactivationPeriod.Should().Be(TimeSpan.FromMinutes(1));

        ActiveHealthCheckConfig active = healthCheck.Active!;
        active.Enabled.Should().BeTrue();
        active.Interval.Should().Be(TimeSpan.FromSeconds(10));
        active.Timeout.Should().Be(TimeSpan.FromSeconds(5));
        active.Policy.Should().Be("ConsecutiveFailures");
        active.Path.Should().Be("/health");
        active.Query.Should().Be("?probe=1");

        HttpClientConfig httpClient = config.HttpClient!;
        httpClient.SslProtocols.Should().Be(SslProtocols.None);
        httpClient.DangerousAcceptAnyServerCertificate.Should().BeTrue();
        httpClient.MaxConnectionsPerServer.Should().Be(10);
        httpClient.EnableMultipleHttp2Connections.Should().BeTrue();
        httpClient.RequestHeaderEncoding.Should().Be("utf-8");
        httpClient.ResponseHeaderEncoding.Should().Be("latin1");

        WebProxyConfig webProxy = httpClient.WebProxy!;
        webProxy.Address.Should().Be(new Uri("http://proxy.example.com:8080"));
        webProxy.BypassOnLocal.Should().BeTrue();
        webProxy.UseDefaultCredentials.Should().BeTrue();

        ForwarderRequestConfig httpRequest = config.HttpRequest!;
        httpRequest.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(30));
        httpRequest.Version.Should().Be(new Version(2, 0));
        httpRequest.VersionPolicy.Should().Be(HttpVersionPolicy.RequestVersionOrLower);
        httpRequest.AllowResponseBuffering.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that missing optional sections map to null while destinations stay an empty map.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullSections_WhenOptionalDataIsMissing()
    {
        ClusterEntity cluster = new() { ClusterId = "cluster-1" };

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.Metadata.Should().BeNull();
        config.Destinations.Should().NotBeNull();
        config.Destinations.Should().BeEmpty();
        config.SessionAffinity.Should().BeNull();
        config.HealthCheck.Should().BeNull();
        config.HttpClient.Should().BeNull();
        config.HttpRequest.Should().BeNull();
    }

    /// <summary>
    /// Verifies that a destination without metadata maps to a null dictionary.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullDestinationMetadata_WhenEmpty()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.Destinations[0].Metadata.Clear();

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.Destinations![cluster.Destinations[0].Id.ToString()].Metadata.Should().BeNull();
    }

    /// <summary>
    /// Verifies that an unparsable web proxy address maps to a null <see cref="Uri"/>.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullProxyAddress_WhenAddressIsNotAbsolute()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.HttpClient!.WebProxy!.Address = "proxy.example.com";

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.HttpClient!.WebProxy!.Address.Should().BeNull();
    }

    /// <summary>
    /// Verifies that an unparsable forwarder version maps to a null <see cref="Version"/>.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullVersion_WhenVersionIsUnparsable()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.HttpRequest!.Version = "latest";

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.HttpRequest!.Version.Should().BeNull();
    }

    /// <summary>
    /// Verifies that an unknown cookie secure policy is rejected.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldThrow_WhenCookieSecurePolicyIsUnknown()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.SessionAffinity!.Cookie!.SecurePolicy = (EntitiesEnums.CookieSecurePolicy)int.MaxValue;

        Action act = () => ClusterMapper.ToClusterConfig(cluster);

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("policy");
    }

    /// <summary>
    /// Verifies that an unknown same-site mode is rejected.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldThrow_WhenSameSiteModeIsUnknown()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.SessionAffinity!.Cookie!.SameSite = (EntitiesEnums.SameSiteMode)int.MaxValue;

        Action act = () => ClusterMapper.ToClusterConfig(cluster);

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("mode");
    }

    /// <summary>
    /// Verifies that every cookie secure policy maps to its ASP.NET Core equivalent.
    /// </summary>
    /// <param name="source">The entity secure policy.</param>
    /// <param name="expected">The expected secure policy.</param>
    [Theory]
    [InlineData(null, null)]
    [InlineData(EntitiesEnums.CookieSecurePolicy.None, CookieSecurePolicy.None)]
    [InlineData(EntitiesEnums.CookieSecurePolicy.SameAsRequest, CookieSecurePolicy.SameAsRequest)]
    [InlineData(EntitiesEnums.CookieSecurePolicy.Always, CookieSecurePolicy.Always)]
    public void ToClusterConfig_ShouldMapCookieSecurePolicy(EntitiesEnums.CookieSecurePolicy? source, CookieSecurePolicy? expected)
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.SessionAffinity!.Cookie!.SecurePolicy = source;

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.SessionAffinity!.Cookie!.SecurePolicy.Should().Be(expected);
    }

    /// <summary>
    /// Verifies that every same-site mode maps to its ASP.NET Core equivalent.
    /// </summary>
    /// <param name="source">The entity same-site mode.</param>
    /// <param name="expected">The expected same-site mode.</param>
    [Theory]
    [InlineData(null, null)]
    [InlineData(EntitiesEnums.SameSiteMode.Unspecified, SameSiteMode.Unspecified)]
    [InlineData(EntitiesEnums.SameSiteMode.None, SameSiteMode.None)]
    [InlineData(EntitiesEnums.SameSiteMode.Lax, SameSiteMode.Lax)]
    [InlineData(EntitiesEnums.SameSiteMode.Strict, SameSiteMode.Strict)]
    public void ToClusterConfig_ShouldMapSameSiteMode(EntitiesEnums.SameSiteMode? source, SameSiteMode? expected)
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.SessionAffinity!.Cookie!.SameSite = source;

        var config = ClusterMapper.ToClusterConfig(cluster);

        config.SessionAffinity!.Cookie!.SameSite.Should().Be(expected);
    }

    /// <summary>
    /// Verifies that session affinity without a cookie maps to a null cookie configuration.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullCookie_WhenCookieIsMissing()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.SessionAffinity!.Cookie = null;

        var config = ClusterMapper.ToClusterConfig(cluster);

        SessionAffinityConfig sessionAffinity = config.SessionAffinity!;
        sessionAffinity.Cookie.Should().BeNull();
    }

    /// <summary>
    /// Verifies that missing passive and active health check sections map to null.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullHealthCheckSections_WhenMissing()
    {
        ClusterEntity cluster = CreateFullCluster();
        HealthCheckEntity healthCheckEntity = cluster.HealthCheck!;
        healthCheckEntity.Passive = null;
        healthCheckEntity.Active = null;

        var config = ClusterMapper.ToClusterConfig(cluster);

        HealthCheckConfig healthCheck = config.HealthCheck!;
        healthCheck.Passive.Should().BeNull();
        healthCheck.Active.Should().BeNull();
    }

    /// <summary>
    /// Verifies that an HTTP client without a web proxy maps to a null proxy configuration.
    /// </summary>
    [Fact]
    public void ToClusterConfig_ShouldReturnNullWebProxy_WhenWebProxyIsMissing()
    {
        ClusterEntity cluster = CreateFullCluster();
        cluster.HttpClient!.WebProxy = null;

        var config = ClusterMapper.ToClusterConfig(cluster);

        HttpClientConfig httpClient = config.HttpClient!;
        httpClient.WebProxy.Should().BeNull();
    }

    private static ClusterEntity CreateFullCluster()
    {
        var clusterId = Guid.NewGuid();
        var destinationId = Guid.NewGuid();

        return new ClusterEntity
        {
            Id = clusterId,
            ClusterId = "cluster-1",
            LoadBalancingPolicy = "RoundRobin",
            Metadata =
            [
                new ClusterMetadataEntity { Id = Guid.NewGuid(), ClusterId = clusterId, Key = "team", Value = "checkout" },
            ],
            Destinations =
            [
                new DestinationEntity
                {
                    Id = destinationId,
                    ClusterId = clusterId,
                    Name = "destination-1",
                    Address = "https://destination-1.example.com/",
                    Health = "https://destination-1.example.com/health",
                    Host = "destination.internal",
                    Metadata =
                    [
                        new DestinationMetadataEntity { Id = Guid.NewGuid(), DestinationId = destinationId, Key = "weight", Value = "2" },
                    ],
                },
            ],
            SessionAffinity = new SessionAffinityEntity
            {
                ClusterId = clusterId,
                Enabled = true,
                Policy = "Cookie",
                FailurePolicy = "Redistribute",
                AffinityKeyName = "affinity",
                Cookie = new SessionAffinityCookieEntity
                {
                    Path = "/",
                    Domain = "example.com",
                    HttpOnly = true,
                    SecurePolicy = EntitiesEnums.CookieSecurePolicy.Always,
                    SameSite = EntitiesEnums.SameSiteMode.Lax,
                    Expiration = TimeSpan.FromMinutes(5),
                    MaxAge = TimeSpan.FromMinutes(10),
                    IsEssential = true,
                },
            },
            HealthCheck = new HealthCheckEntity
            {
                ClusterId = clusterId,
                AvailableDestinationsPolicy = "HealthyAndUnknown",
                Passive = new PassiveHealthCheckEntity
                {
                    Enabled = true,
                    Policy = "TransportFailureRate",
                    ReactivationPeriod = TimeSpan.FromMinutes(1),
                },
                Active = new ActiveHealthCheckEntity
                {
                    Enabled = true,
                    Interval = TimeSpan.FromSeconds(10),
                    Timeout = TimeSpan.FromSeconds(5),
                    Policy = "ConsecutiveFailures",
                    Path = "/health",
                    Query = "?probe=1",
                },
            },
            HttpClient = new HttpClientEntity
            {
                ClusterId = clusterId,
                SslProtocols = SslProtocols.None,
                DangerousAcceptAnyServerCertificate = true,
                MaxConnectionsPerServer = 10,
                EnableMultipleHttp2Connections = true,
                RequestHeaderEncoding = "utf-8",
                ResponseHeaderEncoding = "latin1",
                WebProxy = new WebProxyEntity
                {
                    Address = "http://proxy.example.com:8080",
                    BypassOnLocal = true,
                    UseDefaultCredentials = true,
                },
            },
            HttpRequest = new ForwarderRequestEntity
            {
                ClusterId = clusterId,
                ActivityTimeout = TimeSpan.FromSeconds(30),
                Version = "2.0",
                VersionPolicy = HttpVersionPolicy.RequestVersionOrLower,
                AllowResponseBuffering = true,
            },
        };
    }
}
