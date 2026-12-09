using FluentAssertions;
using Yarp.ReverseProxy.Health;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="ActiveHealthCheckBaseContract"/>.
/// </summary>
public sealed class ActiveHealthCheckBaseContractTests
{
    /// <summary>
    /// Verifies that the active policy keeps the YARP default.
    /// </summary>
    [Fact]
    public void Policy_ShouldDefaultToConsecutiveFailures()
    {
        var contract = new ActiveHealthCheckBaseContract();

        contract.Policy.Should().Be(HealthCheckConstants.ActivePolicy.ConsecutiveFailures);
    }

    /// <summary>
    /// Verifies that every optional member defaults to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveOptionalMembersNull()
    {
        var contract = new ActiveHealthCheckBaseContract();

        contract.Enabled.Should().BeNull();
        contract.Interval.Should().BeNull();
        contract.Timeout.Should().BeNull();
        contract.Path.Should().BeNull();
        contract.Query.Should().BeNull();
    }
}
