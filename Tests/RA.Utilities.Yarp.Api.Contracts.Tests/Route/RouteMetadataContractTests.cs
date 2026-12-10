using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Route;

/// <summary>
/// Tests for <see cref="RouteMetadataContract"/>.
/// </summary>
public sealed class RouteMetadataContractTests
{
    /// <summary>
    /// Verifies that the metadata value is required.
    /// </summary>
    [Fact]
    public void Value_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteMetadataContract>(
            nameof(RouteMetadataContract.Value));
    }

    /// <summary>
    /// Verifies that the metadata value round-trips.
    /// </summary>
    [Fact]
    public void Value_ShouldRoundTrip()
    {
        var contract = new RouteMetadataContract { Value = "production" };

        contract.Value.Should().Be("production");
    }
}
