using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="DestinationMetadataContract"/>.
/// </summary>
public sealed class DestinationMetadataContractTests
{
    /// <summary>
    /// Verifies that the metadata value is required.
    /// </summary>
    [Fact]
    public void Value_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<DestinationMetadataContract>(
            nameof(DestinationMetadataContract.Value));
    }

    /// <summary>
    /// Verifies that the metadata value round-trips.
    /// </summary>
    [Fact]
    public void Value_ShouldRoundTrip()
    {
        var contract = new DestinationMetadataContract { Value = "production" };

        contract.Value.Should().Be("production");
    }
}
