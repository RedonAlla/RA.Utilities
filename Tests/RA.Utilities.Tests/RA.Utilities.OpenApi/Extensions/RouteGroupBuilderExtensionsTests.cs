using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.OpenApi.Extensions;
using RA.Utilities.OpenApi.Models;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.Extensions;

/// <summary>
/// Contains unit tests for the <see cref="RouteGroupBuilderExtensions"/> class.
/// </summary>
public class RouteGroupBuilderExtensionsTests
{
    [Fact]
    public void WithGroupSummary_ShouldAddGroupMetadataWithSummary()
    {
        // Arrange
        using ServiceProvider provider = CreateRoutingProvider();
        var routeBuilder = new StubEndpointRouteBuilder(provider);
        RouteGroupBuilder group = routeBuilder.MapGroup("/api");

        // Act
        RouteGroupBuilder result = group.WithGroupSummary("Orders");

        // Assert
        result.Should().BeSameAs(group);
        GroupOpenApiMetadata metadata = GetGroupMetadata(routeBuilder, group);
        metadata.Summary.Should().Be("Orders");
        metadata.Description.Should().BeNull();
    }

    [Fact]
    public void WithGroupDescription_ShouldAddGroupMetadataWithDescription()
    {
        // Arrange
        using ServiceProvider provider = CreateRoutingProvider();
        var routeBuilder = new StubEndpointRouteBuilder(provider);
        RouteGroupBuilder group = routeBuilder.MapGroup("/api");

        // Act
        RouteGroupBuilder result = group.WithGroupDescription("Order operations.");

        // Assert
        result.Should().BeSameAs(group);
        GroupOpenApiMetadata metadata = GetGroupMetadata(routeBuilder, group);
        metadata.Summary.Should().BeNull();
        metadata.Description.Should().Be("Order operations.");
    }

    [Fact]
    public void WithGroupSummaryAndDescription_ShouldChainAndAddBothValues()
    {
        // Arrange
        using ServiceProvider provider = CreateRoutingProvider();
        var routeBuilder = new StubEndpointRouteBuilder(provider);
        RouteGroupBuilder group = routeBuilder.MapGroup("/api");

        // Act
        group.WithGroupSummary("Orders").WithGroupDescription("Order operations.");

        // Assert
        IList<GroupOpenApiMetadata> metadata = GetEndpointMetadata(routeBuilder, group)
            .OfType<GroupOpenApiMetadata>()
            .ToList();

        metadata.Should().HaveCount(2);
        metadata.Should().Contain(item => item.Summary == "Orders");
        metadata.Should().Contain(item => item.Description == "Order operations.");
    }

    [Fact]
    public void WithGroupSummary_WithNullGroup_ShouldThrow()
    {
        // Arrange
        RouteGroupBuilder? group = null;

        // Act
        Action act = () => group!.WithGroupSummary("Orders");

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void WithGroupDescription_WithNullGroup_ShouldThrow()
    {
        // Arrange
        RouteGroupBuilder? group = null;

        // Act
        Action act = () => group!.WithGroupDescription("Order operations.");

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    private static GroupOpenApiMetadata GetGroupMetadata(StubEndpointRouteBuilder routeBuilder, RouteGroupBuilder group)
    {
        return GetEndpointMetadata(routeBuilder, group).OfType<GroupOpenApiMetadata>().Should().ContainSingle().Subject;
    }

    private static EndpointMetadataCollection GetEndpointMetadata(StubEndpointRouteBuilder routeBuilder, RouteGroupBuilder group)
    {
        group.MapGet("/", () => "ok");
        Endpoint endpoint = routeBuilder.DataSources.SelectMany(source => source.Endpoints).Single();
        return endpoint.Metadata;
    }

    private static ServiceProvider CreateRoutingProvider()
    {
        var services = new ServiceCollection();
        services.AddRouting();
        return services.BuildServiceProvider();
    }

    private sealed class StubEndpointRouteBuilder : IEndpointRouteBuilder
    {
        public StubEndpointRouteBuilder(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }

        public IServiceProvider ServiceProvider { get; }

        public ICollection<EndpointDataSource> DataSources { get; } = new List<EndpointDataSource>();

        public IApplicationBuilder CreateApplicationBuilder() => new ApplicationBuilder(ServiceProvider);
    }
}
