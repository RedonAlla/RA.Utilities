using FluentAssertions;
using RA.Utilities.Yarp.Api.Contracts.Validators.Common;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Common;

/// <summary>
/// Tests for <see cref="UriConstraints"/>.
/// </summary>
public sealed class UriConstraintsTests
{
    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://example.com:8443/path")]
    public void AbsoluteHttpUri_ShouldBeValid(string value)
    {
        UriConstraints.IsAbsoluteHttpUri(value).Should().BeTrue();
    }

    [Theory]
    [InlineData("ftp://example.com")]
    [InlineData("/relative/path")]
    [InlineData("example.com")]
    [InlineData("")]
    [InlineData(null)]
    public void NonHttpUri_ShouldBeInvalid(string? value)
    {
        UriConstraints.IsAbsoluteHttpUri(value).Should().BeFalse();
    }
}
