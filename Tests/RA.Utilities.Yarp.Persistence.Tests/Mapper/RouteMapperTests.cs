using System;
using System.Collections.Generic;
using FluentAssertions;
using RA.Utilities.Yarp.Entities;
using RA.Utilities.Yarp.Persistence.Mapper;
using Yarp.ReverseProxy.Configuration;
using EntityHeaderMode = RA.Utilities.Yarp.Entities.Enums.HeaderMatchMode;
using EntityQueryMode = RA.Utilities.Yarp.Entities.Enums.QueryParameterMatchMode;

namespace RA.Utilities.Yarp.Persistence.Tests.Mapper;

/// <summary>
/// Tests for <see cref="RouteMapper"/>.
/// </summary>
public sealed class RouteMapperTests
{
    /// <summary>
    /// Verifies that every route section is mapped to its YARP equivalent.
    /// </summary>
    [Fact]
    public void ToRouteConfig_ShouldMapEverySection()
    {
        RouteEntity route = CreateFullRoute();

        var config = RouteMapper.ToRouteConfig(route);

        config.RouteId.Should().Be("route-1");
        config.ClusterId.Should().Be("cluster-1");
        config.Order.Should().Be(1);
        config.AuthorizationPolicy.Should().Be("Default");
        config.RateLimiterPolicy.Should().Be("Default");
        config.OutputCachePolicy.Should().Be("Default");
        config.TimeoutPolicy.Should().Be("Default");
        config.Timeout.Should().Be(TimeSpan.FromSeconds(15));
        config.CorsPolicy.Should().Be("Default");
        config.MaxRequestBodySize.Should().Be(1024);

        config.Metadata.Should().NotBeNull();
        config.Metadata["team"].Should().Be("checkout");

        RouteMatch match = config.Match;
        match.Methods.Should().BeEquivalentTo("GET", "POST");
        match.Path.Should().Be("/api/{**catch-all}");
        match.Hosts.Should().BeEquivalentTo("example.com");

        RouteQueryParameter queryParameter = match.QueryParameters.Should().ContainSingle().Subject;
        queryParameter.Name.Should().Be("version");
        queryParameter.Values.Should().BeEquivalentTo("v1", "v2");
        queryParameter.Mode.Should().Be(QueryParameterMatchMode.Contains);
        queryParameter.IsCaseSensitive.Should().BeTrue();

        RouteHeader header = match.Headers.Should().ContainSingle().Subject;
        header.Name.Should().Be("X-Tenant");
        header.Values.Should().BeEquivalentTo("checkout");
        header.Mode.Should().Be(HeaderMatchMode.HeaderPrefix);
        header.IsCaseSensitive.Should().BeTrue();

        config.Transforms.Should().NotBeNull();
        IReadOnlyList<IReadOnlyDictionary<string, string>> transforms = config.Transforms;
        transforms.Should().HaveCount(3);
        transforms[0].Should().HaveCount(1);
        transforms[0]["PathRemovePrefix"].Should().Be("/api");
        transforms[1].Should().HaveCount(2);
        transforms[1]["RequestHeader"].Should().Be("x-one");
        transforms[1]["RequestHeaderRemove"].Should().Be("x-remove");
        transforms[2]["ResponseHeader"].Should().Be("x-two");
    }

    /// <summary>
    /// Verifies that missing optional sections map to null while match collections stay empty.
    /// </summary>
    [Fact]
    public void ToRouteConfig_ShouldReturnNullSections_WhenOptionalDataIsMissing()
    {
        RouteEntity route = CreateMinimalRoute();

        var config = RouteMapper.ToRouteConfig(route);

        config.ClusterId.Should().BeNull();
        config.Metadata.Should().BeNull();
        config.Transforms.Should().BeNull();

        RouteMatch match = config.Match;
        match.Methods.Should().BeNull();
        match.Hosts.Should().BeNull();
        match.Path.Should().BeNull();
        match.QueryParameters.Should().NotBeNull();
        match.QueryParameters.Should().BeEmpty();
        match.Headers.Should().NotBeNull();
        match.Headers.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that every query parameter match mode maps to its YARP equivalent.
    /// </summary>
    /// <param name="source">The entity match mode.</param>
    /// <param name="expected">The expected YARP match mode.</param>
    [Theory]
    [InlineData(EntityQueryMode.Exact, QueryParameterMatchMode.Exact)]
    [InlineData(EntityQueryMode.Contains, QueryParameterMatchMode.Contains)]
    [InlineData(EntityQueryMode.NotContains, QueryParameterMatchMode.NotContains)]
    [InlineData(EntityQueryMode.Prefix, QueryParameterMatchMode.Prefix)]
    [InlineData(EntityQueryMode.Exists, QueryParameterMatchMode.Exists)]
    public void ToRouteConfig_ShouldMapQueryParameterMode(EntityQueryMode source, QueryParameterMatchMode expected)
    {
        RouteEntity route = CreateMinimalRoute();
        route.Match.QueryParameters = [new RouteQueryParameterEntity { Name = "version", Mode = source }];

        var config = RouteMapper.ToRouteConfig(route);

        config.Match.QueryParameters![0].Mode.Should().Be(expected);
    }

    /// <summary>
    /// Verifies that every header match mode maps to its YARP equivalent.
    /// </summary>
    /// <param name="source">The entity match mode.</param>
    /// <param name="expected">The expected YARP match mode.</param>
    [Theory]
    [InlineData(EntityHeaderMode.ExactHeader, HeaderMatchMode.ExactHeader)]
    [InlineData(EntityHeaderMode.HeaderPrefix, HeaderMatchMode.HeaderPrefix)]
    [InlineData(EntityHeaderMode.Contains, HeaderMatchMode.Contains)]
    [InlineData(EntityHeaderMode.NotContains, HeaderMatchMode.NotContains)]
    [InlineData(EntityHeaderMode.Exists, HeaderMatchMode.Exists)]
    [InlineData(EntityHeaderMode.NotExists, HeaderMatchMode.NotExists)]
    public void ToRouteConfig_ShouldMapHeaderMode(EntityHeaderMode source, HeaderMatchMode expected)
    {
        RouteEntity route = CreateMinimalRoute();
        route.Match.Headers = [new RouteHeaderEntity { Name = "X-Tenant", Mode = source }];

        var config = RouteMapper.ToRouteConfig(route);

        config.Match.Headers![0].Mode.Should().Be(expected);
    }

    /// <summary>
    /// Verifies that an unknown query parameter match mode is rejected.
    /// </summary>
    [Fact]
    public void ToRouteConfig_ShouldThrow_WhenQueryParameterModeIsUnknown()
    {
        RouteEntity route = CreateMinimalRoute();
        route.Match.QueryParameters = [new RouteQueryParameterEntity { Name = "version", Mode = (EntityQueryMode)int.MaxValue }];

        Action act = () => RouteMapper.ToRouteConfig(route);

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("mode");
    }

    /// <summary>
    /// Verifies that an unknown header match mode is rejected.
    /// </summary>
    [Fact]
    public void ToRouteConfig_ShouldThrow_WhenHeaderModeIsUnknown()
    {
        RouteEntity route = CreateMinimalRoute();
        route.Match.Headers = [new RouteHeaderEntity { Name = "X-Tenant", Mode = (EntityHeaderMode)int.MaxValue }];

        Action act = () => RouteMapper.ToRouteConfig(route);

        act.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("mode");
    }

    private static RouteEntity CreateMinimalRoute() => new() { RouteId = "route-1", Match = new RouteMatchEntity() };

    private static RouteEntity CreateFullRoute()
    {
        var routeId = Guid.NewGuid();
        var matchId = Guid.NewGuid();

        return new RouteEntity
        {
            Id = routeId,
            RouteId = "route-1",
            Order = 1,
            Cluster = new ClusterEntity { ClusterId = "cluster-1" },
            AuthorizationPolicy = "Default",
            RateLimiterPolicy = "Default",
            OutputCachePolicy = "Default",
            TimeoutPolicy = "Default",
            Timeout = TimeSpan.FromSeconds(15),
            CorsPolicy = "Default",
            MaxRequestBodySize = 1024,
            Metadata =
            [
                new RouteMetadataEntity { Id = Guid.NewGuid(), RouteId = routeId, Key = "team", Value = "checkout" },
            ],
            Match = new RouteMatchEntity
            {
                Id = matchId,
                RouteId = routeId,
                Methods = ["GET", "POST"],
                Path = "/api/{**catch-all}",
                Hosts =
                [
                    new RouteHostEntity { Id = Guid.NewGuid(), RouteMatchId = matchId, Host = "example.com" },
                ],
                QueryParameters =
                [
                    new RouteQueryParameterEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "version",
                        Values = ["v1", "v2"],
                        Mode = EntityQueryMode.Contains,
                        IsCaseSensitive = true,
                    },
                ],
                Headers =
                [
                    new RouteHeaderEntity
                    {
                        Id = Guid.NewGuid(),
                        RouteMatchId = matchId,
                        Name = "X-Tenant",
                        Values = ["checkout"],
                        Mode = EntityHeaderMode.HeaderPrefix,
                        IsCaseSensitive = true,
                    },
                ],
            },
            Transforms =
            [
                new RouteTransformEntity { Id = Guid.NewGuid(), RouteId = routeId, Position = 2, Key = "ResponseHeader", Value = "x-two" },
                new RouteTransformEntity { Id = Guid.NewGuid(), RouteId = routeId, Position = 0, Key = "PathRemovePrefix", Value = "/api" },
                new RouteTransformEntity { Id = Guid.NewGuid(), RouteId = routeId, Position = 1, Key = "RequestHeader", Value = "x-one" },
                new RouteTransformEntity { Id = Guid.NewGuid(), RouteId = routeId, Position = 1, Key = "RequestHeaderRemove", Value = "x-remove" },
            ],
        };
    }
}
