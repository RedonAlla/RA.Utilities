using System;
using System.Net.Http;
using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="ForwarderContractValidator{T}"/>.
/// </summary>
public sealed class ForwarderContractValidatorTests
{
    [Fact]
    public void Defaults_ShouldPass()
    {
        new ForwarderContractValidator<ForwarderRequestBaseContract>()
            .TestValidate(new ForwarderRequestBaseContract())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    public void SupportedVersion_ShouldPass(int major, int minor)
    {
        var contract = new ForwarderRequestBaseContract { Version = new Version(major, minor) };

        new ForwarderContractValidator<ForwarderRequestBaseContract>()
            .TestValidate(contract)
            .ShouldNotHaveValidationErrorFor(r => r.Version);
    }

    [Fact]
    public void UnsupportedVersion_ShouldFail()
    {
        var contract = new ForwarderRequestBaseContract { Version = new Version(4, 0) };

        new ForwarderContractValidator<ForwarderRequestBaseContract>()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(r => r.Version);
    }

    [Fact]
    public void ValidVersionPolicy_ShouldPass()
    {
        var contract = new ForwarderRequestBaseContract
        {
            VersionPolicy = HttpVersionPolicy.RequestVersionOrLower,
        };

        new ForwarderContractValidator<ForwarderRequestBaseContract>()
            .TestValidate(contract)
            .ShouldNotHaveValidationErrorFor(r => r.VersionPolicy);
    }

    [Fact]
    public void InvalidVersionPolicy_ShouldFail()
    {
        var contract = new ForwarderRequestBaseContract
        {
            VersionPolicy = (HttpVersionPolicy)99,
        };

        new ForwarderContractValidator<ForwarderRequestBaseContract>()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(r => r.VersionPolicy);
    }
}
