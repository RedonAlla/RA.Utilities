using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="RouteMatchBaseContract"/>.
/// </summary>
public sealed class RouteMatchBaseContractTests
{
    /// <summary>
    /// Verifies that every optional criterion defaults to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryCriterionNull()
    {
        var contract = new RouteMatchBaseContract();

        contract.Methods.Should().BeNull();
        contract.Hosts.Should().BeNull();
        contract.Path.Should().BeNull();
        contract.QueryParameters.Should().BeNull();
        contract.Headers.Should().BeNull();
    }

    /// <summary>
    /// Verifies that the composed criteria are exposed unchanged.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        var header = new RouteHeaderBaseContract { Name = "x-tenant" };
        var parameter = new RouteQueryParameterBaseContract { Name = "v" };

        var contract = new RouteMatchBaseContract
        {
            Methods = ["GET"],
            Hosts = ["api.example.com"],
            Path = "/api/{**catch-all}",
            Headers = [header],
            QueryParameters = [parameter],
        };

        contract.Methods.Should().Equal("GET");
        contract.Hosts.Should().Equal("api.example.com");
        contract.Path.Should().Be("/api/{**catch-all}");
        contract.Headers.Should().ContainSingle().Which.Should().BeSameAs(header);
        contract.QueryParameters.Should().ContainSingle().Which.Should().BeSameAs(parameter);
    }
}
