using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="WebProxyBaseContract"/>.
/// </summary>
public sealed class WebProxyBaseContractTests
{
    /// <summary>
    /// Verifies that every member defaults to <c>null</c> so the documented <c>false</c> defaults are applied by the consumer.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryMemberNull()
    {
        var contract = new WebProxyBaseContract();

        contract.Address.Should().BeNull();
        contract.BypassOnLocal.Should().BeNull();
        contract.UseDefaultCredentials.Should().BeNull();
    }
}
