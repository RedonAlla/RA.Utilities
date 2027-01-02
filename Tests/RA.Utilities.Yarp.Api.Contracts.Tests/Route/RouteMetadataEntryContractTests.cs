using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Route;

/// <summary>
/// Tests for <see cref="RouteMetadataEntryContract"/>.
/// </summary>
public sealed class RouteMetadataEntryContractTests
{
    /// <summary>
    /// Verifies that the metadata key is required.
    /// </summary>
    [Fact]
    public void Key_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteMetadataEntryContract>(
            nameof(RouteMetadataEntryContract.Key));
    }

    /// <summary>
    /// Verifies that the metadata value is required.
    /// </summary>
    [Fact]
    public void Value_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteMetadataEntryContract>(
            nameof(RouteMetadataEntryContract.Value));
    }

    /// <summary>
    /// Verifies that the key and value round-trip.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        var contract = new RouteMetadataEntryContract { Key = "team", Value = "checkout" };

        contract.Key.Should().Be("team");
        contract.Value.Should().Be("checkout");
    }
}
