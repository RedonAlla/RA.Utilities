using FluentAssertions;
using Microsoft.Extensions.Primitives;
using Yarp.ReverseProxy.Configuration;

namespace RA.Utilities.Yarp.Persistence.Tests;

/// <summary>
/// Tests for <see cref="DataStoreProxyConfig"/>.
/// </summary>
public sealed class DataStoreProxyConfigTests
{
    /// <summary>
    /// Verifies that the constructor exposes the supplied configuration and an unchanged token.
    /// </summary>
    [Fact]
    public void Constructor_ShouldExposeRoutesClustersAndUnchangedToken()
    {
        RouteConfig[] routes = [new() { RouteId = "route-1" }];
        ClusterConfig[] clusters = [new() { ClusterId = "cluster-1" }];

        using var config = new DataStoreProxyConfig(routes, clusters);

        config.Routes.Should().BeSameAs(routes);
        config.Clusters.Should().BeSameAs(clusters);
        config.ChangeToken.Should().NotBeNull();
        config.ChangeToken.HasChanged.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that signaling a change cancels the previous token and replaces it with a fresh one.
    /// </summary>
    [Fact]
    public void SignalChange_ShouldCancelPreviousTokenAndReplaceIt()
    {
        using var config = new DataStoreProxyConfig([], []);
        IChangeToken previousToken = config.ChangeToken;

        config.SignalChange();

        previousToken.HasChanged.Should().BeTrue();
        config.ChangeToken.Should().NotBeSameAs(previousToken);
        config.ChangeToken.HasChanged.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that each signal cancels only the token that was current at that moment.
    /// </summary>
    [Fact]
    public void SignalChange_ShouldCancelTokensIndependently()
    {
        using var config = new DataStoreProxyConfig([], []);
        IChangeToken firstToken = config.ChangeToken;

        config.SignalChange();
        IChangeToken secondToken = config.ChangeToken;

        config.SignalChange();

        firstToken.HasChanged.Should().BeTrue();
        secondToken.HasChanged.Should().BeTrue();
        config.ChangeToken.HasChanged.Should().BeFalse();
    }
}
