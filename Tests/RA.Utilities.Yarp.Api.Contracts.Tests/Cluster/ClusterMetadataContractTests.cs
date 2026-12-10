using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Cluster;

/// <summary>
/// Tests for <see cref="ClusterMetadataContract"/>.
/// </summary>
public sealed class ClusterMetadataContractTests
{
    /// <summary>
    /// Verifies that the metadata value is required.
    /// </summary>
    [Fact]
    public void Value_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<ClusterMetadataContract>(
            nameof(ClusterMetadataContract.Value));
    }

    /// <summary>
    /// Verifies that the metadata value round-trips.
    /// </summary>
    [Fact]
    public void Value_ShouldRoundTrip()
    {
        var contract = new ClusterMetadataContract { Value = "production" };

        contract.Value.Should().Be("production");
    }
}
