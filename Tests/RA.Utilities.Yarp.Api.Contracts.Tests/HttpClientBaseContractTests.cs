using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="HttpClientBaseContract"/>.
/// </summary>
public sealed class HttpClientBaseContractTests
{
    /// <summary>
    /// Verifies that every member defaults to <c>null</c> so the handler defaults are applied by the consumer.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryMemberNull()
    {
        var contract = new HttpClientBaseContract();

        contract.SslProtocols.Should().BeNull();
        contract.DangerousAcceptAnyServerCertificate.Should().BeNull();
        contract.MaxConnectionsPerServer.Should().BeNull();
        contract.WebProxy.Should().BeNull();
        contract.EnableMultipleHttp2Connections.Should().BeNull();
        contract.RequestHeaderEncoding.Should().BeNull();
        contract.ResponseHeaderEncoding.Should().BeNull();
    }

    /// <summary>
    /// Verifies that the web proxy section is exposed unchanged.
    /// </summary>
    [Fact]
    public void WebProxy_ShouldRoundTrip()
    {
        var webProxy = new WebProxyBaseContract { Address = "http://proxy.example.com:8080" };

        var contract = new HttpClientBaseContract { WebProxy = webProxy };

        contract.WebProxy.Should().BeSameAs(webProxy);
    }
}
