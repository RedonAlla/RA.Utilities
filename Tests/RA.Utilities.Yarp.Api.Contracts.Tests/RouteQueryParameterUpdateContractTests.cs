using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="RouteQueryParameterUpdateContract"/>.
/// </summary>
public sealed class RouteQueryParameterUpdateContractTests
{
    /// <summary>
    /// Verifies that the update contract does not carry the query parameter name.
    /// </summary>
    [Fact]
    public void Name_ShouldNotBeExposed()
    {
        ContractAssertions.AssertNoProperty<RouteQueryParameterUpdateContract>("Name");
    }

    /// <summary>
    /// Verifies that the replacement criteria default to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveReplacementCriteriaNull()
    {
        var contract = new RouteQueryParameterUpdateContract();

        contract.Values.Should().BeNull();
        contract.Mode.Should().BeNull();
        contract.IsCaseSensitive.Should().BeNull();
    }
}
