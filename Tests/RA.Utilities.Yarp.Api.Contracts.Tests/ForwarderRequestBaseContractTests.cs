using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="ForwarderRequestBaseContract"/>.
/// </summary>
public sealed class ForwarderRequestBaseContractTests
{
    /// <summary>
    /// Verifies that every member defaults to <c>null</c> so the YARP defaults are applied by the consumer.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryMemberNull()
    {
        var contract = new ForwarderRequestBaseContract();

        contract.ActivityTimeout.Should().BeNull();
        contract.Version.Should().BeNull();
        contract.VersionPolicy.Should().BeNull();
        contract.AllowResponseBuffering.Should().BeNull();
    }

    /// <summary>
    /// Verifies that the activity timeout and HTTP version round-trip.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        var contract = new ForwarderRequestBaseContract
        {
            ActivityTimeout = TimeSpan.FromSeconds(60),
            Version = new Version(2, 0),
        };

        contract.ActivityTimeout.Should().Be(TimeSpan.FromSeconds(60));
        contract.Version.Should().Be(new Version(2, 0));
    }
}
