using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="RouteHeaderUpdateContract"/>.
/// </summary>
public sealed class RouteHeaderUpdateContractTests
{
    /// <summary>
    /// Verifies that the update contract does not carry the header name.
    /// </summary>
    [Fact]
    public void Name_ShouldNotBeExposed()
    {
        ContractAssertions.AssertNoProperty<RouteHeaderUpdateContract>("Name");
    }

    /// <summary>
    /// Verifies that the replacement criteria default to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveReplacementCriteriaNull()
    {
        var contract = new RouteHeaderUpdateContract();

        contract.Values.Should().BeNull();
        contract.Mode.Should().BeNull();
        contract.IsCaseSensitive.Should().BeNull();
    }
}
