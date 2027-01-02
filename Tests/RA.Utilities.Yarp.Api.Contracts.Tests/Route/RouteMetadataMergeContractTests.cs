using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Route;

/// <summary>
/// Tests for <see cref="RouteMetadataMergeContract"/>.
/// </summary>
public sealed class RouteMetadataMergeContractTests
{
    /// <summary>
    /// Verifies that the entries collection is required.
    /// </summary>
    [Fact]
    public void Entries_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<RouteMetadataMergeContract>(
            nameof(RouteMetadataMergeContract.Entries));
    }

    /// <summary>
    /// Verifies that the entries round-trip.
    /// </summary>
    [Fact]
    public void Entries_ShouldRoundTrip()
    {
        RouteMetadataEntryContract[] entries =
        [
            new RouteMetadataEntryContract { Key = "team", Value = "checkout" },
        ];

        var contract = new RouteMetadataMergeContract { Entries = entries };

        contract.Entries.Should().BeSameAs(entries);
    }
}
