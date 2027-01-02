using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Cluster;

/// <summary>
/// Tests for <see cref="ClusterMetadataMergeContract"/>.
/// </summary>
public sealed class ClusterMetadataMergeContractTests
{
    /// <summary>
    /// Verifies that the entries collection is required.
    /// </summary>
    [Fact]
    public void Entries_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<ClusterMetadataMergeContract>(
            nameof(ClusterMetadataMergeContract.Entries));
    }

    /// <summary>
    /// Verifies that the entries round-trip.
    /// </summary>
    [Fact]
    public void Entries_ShouldRoundTrip()
    {
        ClusterMetadataEntryContract[] entries =
        [
            new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
        ];

        var contract = new ClusterMetadataMergeContract { Entries = entries };

        contract.Entries.Should().BeSameAs(entries);
    }
}
