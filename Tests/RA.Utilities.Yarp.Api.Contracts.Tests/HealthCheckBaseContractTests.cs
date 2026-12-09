using FluentAssertions;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="HealthCheckBaseContract"/>.
/// </summary>
public sealed class HealthCheckBaseContractTests
{
    /// <summary>
    /// Verifies that the destinations policy keeps the YARP default.
    /// </summary>
    [Fact]
    public void AvailableDestinationsPolicy_ShouldDefaultToHealthyOrPanic()
    {
        var contract = new HealthCheckBaseContract();

        contract.AvailableDestinationsPolicy.Should().Be(HealthCheckConstants.AvailableDestinations.HealthyOrPanic);
    }

    /// <summary>
    /// Verifies that the active and passive sections default to <c>null</c>.
    /// </summary>
    [Fact]
    public void ActiveAndPassive_ShouldDefaultToNull()
    {
        var contract = new HealthCheckBaseContract();

        contract.Active.Should().BeNull();
        contract.Passive.Should().BeNull();
    }
}
