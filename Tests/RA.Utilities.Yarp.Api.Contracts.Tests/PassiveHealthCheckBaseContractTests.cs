using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="PassiveHealthCheckBaseContract"/>.
/// </summary>
public sealed class PassiveHealthCheckBaseContractTests
{
    /// <summary>
    /// Verifies that every member defaults to <c>null</c> so the YARP defaults are applied by the consumer.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryMemberNull()
    {
        var contract = new PassiveHealthCheckBaseContract();

        contract.Enabled.Should().BeNull();
        contract.Policy.Should().BeNull();
        contract.ReactivationPeriod.Should().BeNull();
    }
}
