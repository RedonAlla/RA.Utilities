using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="SessionAffinityBaseContract"/>.
/// </summary>
public sealed class SessionAffinityBaseContractTests
{
    /// <summary>
    /// Verifies that the affinity key name is required.
    /// </summary>
    [Fact]
    public void AffinityKeyName_ShouldBeRequired()
    {
        ContractAssertions.AssertRequired<SessionAffinityBaseContract>(
            nameof(SessionAffinityBaseContract.AffinityKeyName));
    }

    /// <summary>
    /// Verifies that every optional member defaults to <c>null</c>.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveOptionalMembersNull()
    {
        var contract = new SessionAffinityBaseContract { AffinityKeyName = "ARRAffinity" };

        contract.Enabled.Should().BeNull();
        contract.Policy.Should().BeNull();
        contract.FailurePolicy.Should().BeNull();
        contract.Cookie.Should().BeNull();
    }
}
