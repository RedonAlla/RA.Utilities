using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Cluster;

/// <summary>
/// Tests for <see cref="ClusterMetadataEntryContract"/>.
/// </summary>
public sealed class ClusterMetadataEntryContractTests
{
    /// <summary>
    /// Verifies that the metadata key is required.
    /// </summary>
    [Fact]
    public void Key_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<ClusterMetadataEntryContract>(
            nameof(ClusterMetadataEntryContract.Key));
    }

    /// <summary>
    /// Verifies that the metadata value is required.
    /// </summary>
    [Fact]
    public void Value_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<ClusterMetadataEntryContract>(
            nameof(ClusterMetadataEntryContract.Value));
    }

    /// <summary>
    /// Verifies that the key and value round-trip.
    /// </summary>
    [Fact]
    public void Properties_ShouldRoundTrip()
    {
        var contract = new ClusterMetadataEntryContract { Key = "team", Value = "checkout" };

        contract.Key.Should().Be("team");
        contract.Value.Should().Be("checkout");
    }
}
