using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="DestinationBaseContract"/>.
/// </summary>
public sealed class DestinationBaseContractTests
{
    /// <summary>
    /// Verifies that the destination name and address are required.
    /// </summary>
    [Fact]
    public void RequiredMembers_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<DestinationBaseContract>(nameof(DestinationBaseContract.Name));
        ContractAssertions.AssertRequired<DestinationBaseContract>(nameof(DestinationBaseContract.Address));
    }

    /// <summary>
    /// Verifies that the optional members default to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveOptionalsNull()
    {
        var contract = new DestinationBaseContract
        {
            Name = "catalog-1",
            Address = "https://catalog-1.internal/",
        };

        contract.Health.Should().BeNull();
        contract.Metadata.Should().BeNull();
        contract.Host.Should().BeNull();
    }

    /// <summary>
    /// Verifies that the metadata dictionary is exposed unchanged.
    /// </summary>
    [Fact]
    public void Metadata_ShouldRoundTrip()
    {
        var metadata = new Dictionary<string, string> { ["region"] = "eu-west" };

        var contract = new DestinationBaseContract
        {
            Name = "catalog-1",
            Address = "https://catalog-1.internal/",
            Health = "https://catalog-1.internal/health",
            Host = "catalog.internal",
            Metadata = metadata,
        };

        contract.Metadata.Should().BeSameAs(metadata);
        contract.Health.Should().Be("https://catalog-1.internal/health");
        contract.Host.Should().Be("catalog.internal");
    }
}
