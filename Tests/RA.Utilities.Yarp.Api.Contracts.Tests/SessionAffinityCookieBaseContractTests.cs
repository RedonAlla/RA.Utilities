using FluentAssertions;

namespace RA.Utilities.Yarp.Api.Contracts.Tests;

/// <summary>
/// Tests for <see cref="SessionAffinityCookieBaseContract"/>.
/// </summary>
public sealed class SessionAffinityCookieBaseContractTests
{
    /// <summary>
    /// Verifies that every cookie member defaults to <c>null</c> so the documented defaults are applied by the consumer.
    /// </summary>
    [Fact]
    public void Defaults_ShouldLeaveEveryMemberNull()
    {
        var contract = new SessionAffinityCookieBaseContract();

        contract.Path.Should().BeNull();
        contract.Domain.Should().BeNull();
        contract.HttpOnly.Should().BeNull();
        contract.SecurePolicy.Should().BeNull();
        contract.SameSite.Should().BeNull();
        contract.Expiration.Should().BeNull();
        contract.MaxAge.Should().BeNull();
        contract.IsEssential.Should().BeNull();
    }
}
