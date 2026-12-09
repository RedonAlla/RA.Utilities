using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="RouteQueryParameterBaseContract"/>.
/// </summary>
public sealed class RouteQueryParameterBaseContractTests
{
    /// <summary>
    /// Verifies that the query parameter name is required.
    /// </summary>
    [Fact]
    public void Name_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteQueryParameterBaseContract>(
            nameof(RouteQueryParameterBaseContract.Name));
    }

    /// <summary>
    /// Verifies that the optional comparison properties default to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveOptionalPropertiesNull()
    {
        var contract = new RouteQueryParameterBaseContract { Name = "v" };

        contract.Values.Should().BeNull();
        contract.Mode.Should().BeNull();
        contract.IsCaseSensitive.Should().BeNull();
    }
}
