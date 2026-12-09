using System;
using FluentAssertions;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.Persistence.Tests.Entities;

/// <summary>
/// Tests that the entity identifiers, foreign keys and back-navigation properties
/// round-trip through their accessors.
/// </summary>
public sealed class EntityPropertyTests
{
    /// <summary>
    /// Verifies that the identifier, foreign key and navigation of
    /// <see cref="ActiveHealthCheckEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void ActiveHealthCheckEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var healthCheck = new HealthCheckEntity();
        var entity = new ActiveHealthCheckEntity
        {
            Id = Guid.NewGuid(),
            HealthCheckId = Guid.NewGuid(),
            HealthCheck = healthCheck,
        };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.HealthCheckId.Should().NotBe(Guid.Empty);
        entity.HealthCheck.Should().BeSameAs(healthCheck);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="ClusterMetadataEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void ClusterMetadataEntity_ShouldRoundTripNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new ClusterMetadataEntity { Cluster = cluster };

        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="DestinationEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void DestinationEntity_ShouldRoundTripNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new DestinationEntity { Name = "destination", Cluster = cluster };

        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="DestinationMetadataEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void DestinationMetadataEntity_ShouldRoundTripNavigation()
    {
        var destination = new DestinationEntity { Name = "destination" };
        var entity = new DestinationMetadataEntity { Destination = destination };

        entity.Destination.Should().BeSameAs(destination);
    }

    /// <summary>
    /// Verifies that the identifier and navigation of <see cref="ForwarderRequestEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void ForwarderRequestEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new ForwarderRequestEntity { Id = Guid.NewGuid(), Cluster = cluster };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the identifier and navigation of <see cref="HealthCheckEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void HealthCheckEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new HealthCheckEntity { Id = Guid.NewGuid(), Cluster = cluster };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the identifier and navigation of <see cref="HttpClientEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void HttpClientEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new HttpClientEntity { Id = Guid.NewGuid(), Cluster = cluster };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the identifier, foreign key and navigation of
    /// <see cref="PassiveHealthCheckEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void PassiveHealthCheckEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var healthCheck = new HealthCheckEntity();
        var entity = new PassiveHealthCheckEntity
        {
            Id = Guid.NewGuid(),
            HealthCheckId = Guid.NewGuid(),
            HealthCheck = healthCheck,
        };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.HealthCheckId.Should().NotBe(Guid.Empty);
        entity.HealthCheck.Should().BeSameAs(healthCheck);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteHeaderEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteHeaderEntity_ShouldRoundTripNavigation()
    {
        var routeMatch = new RouteMatchEntity();
        var entity = new RouteHeaderEntity { RouteMatch = routeMatch };

        entity.RouteMatch.Should().BeSameAs(routeMatch);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteHostEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteHostEntity_ShouldRoundTripNavigation()
    {
        var routeMatch = new RouteMatchEntity();
        var entity = new RouteHostEntity { RouteMatch = routeMatch };

        entity.RouteMatch.Should().BeSameAs(routeMatch);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteMatchEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteMatchEntity_ShouldRoundTripNavigation()
    {
        var route = new RouteEntity();
        var entity = new RouteMatchEntity { Route = route };

        entity.Route.Should().BeSameAs(route);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteMetadataEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteMetadataEntity_ShouldRoundTripNavigation()
    {
        var route = new RouteEntity();
        var entity = new RouteMetadataEntity { Route = route };

        entity.Route.Should().BeSameAs(route);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteQueryParameterEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteQueryParameterEntity_ShouldRoundTripNavigation()
    {
        var routeMatch = new RouteMatchEntity();
        var entity = new RouteQueryParameterEntity { RouteMatch = routeMatch };

        entity.RouteMatch.Should().BeSameAs(routeMatch);
    }

    /// <summary>
    /// Verifies that the navigation of <see cref="RouteTransformEntity"/> round-trips.
    /// </summary>
    [Fact]
    public void RouteTransformEntity_ShouldRoundTripNavigation()
    {
        var route = new RouteEntity();
        var entity = new RouteTransformEntity { Route = route };

        entity.Route.Should().BeSameAs(route);
    }

    /// <summary>
    /// Verifies that the identifier, foreign key and navigation of
    /// <see cref="SessionAffinityCookieEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void SessionAffinityCookieEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var sessionAffinity = new SessionAffinityEntity();
        var entity = new SessionAffinityCookieEntity
        {
            Id = Guid.NewGuid(),
            SessionAffinityId = Guid.NewGuid(),
            SessionAffinity = sessionAffinity,
        };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.SessionAffinityId.Should().NotBe(Guid.Empty);
        entity.SessionAffinity.Should().BeSameAs(sessionAffinity);
    }

    /// <summary>
    /// Verifies that the identifier and navigation of <see cref="SessionAffinityEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void SessionAffinityEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var cluster = new ClusterEntity();
        var entity = new SessionAffinityEntity { Id = Guid.NewGuid(), Cluster = cluster };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.Cluster.Should().BeSameAs(cluster);
    }

    /// <summary>
    /// Verifies that the identifier, foreign key and navigation of <see cref="WebProxyEntity"/> round-trip.
    /// </summary>
    [Fact]
    public void WebProxyEntity_ShouldRoundTripIdentifiersAndNavigation()
    {
        var httpClient = new HttpClientEntity();
        var entity = new WebProxyEntity
        {
            Id = Guid.NewGuid(),
            HttpClientId = Guid.NewGuid(),
            HttpClient = httpClient,
        };

        entity.Id.Should().NotBe(Guid.Empty);
        entity.HttpClientId.Should().NotBe(Guid.Empty);
        entity.HttpClient.Should().BeSameAs(httpClient);
    }
}
