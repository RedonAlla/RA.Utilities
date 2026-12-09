using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="RouteHeaderBaseContract"/>.
/// </summary>
public sealed class RouteHeaderBaseContractTests
{
    /// <summary>
    /// Verifies that the header name is required.
    /// </summary>
    [Fact]
    public void Name_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteHeaderBaseContract>(nameof(RouteHeaderBaseContract.Name));
    }

    /// <summary>
    /// Verifies that the optional comparison properties default to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveOptionalPropertiesNull()
    {
        var contract = new RouteHeaderBaseContract { Name = "x-tenant" };

        contract.Values.Should().BeNull();
        contract.Mode.Should().BeNull();
        contract.IsCaseSensitive.Should().BeNull();
    }
}
