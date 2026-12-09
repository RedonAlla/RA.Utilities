using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="DestinationContractValidator"/>.
/// </summary>
public sealed class DestinationContractValidatorTests
{
    [Fact]
    public void ValidDestination_ShouldPass()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.example.com/",
            Health = "https://orders-a.example.com/health",
        };

        new DestinationContractValidator().TestValidate(destination).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Name_ShouldBeRequired()
    {
        var destination = new DestinationBaseContract
        {
            Name = "",
            Address = "https://orders-a.example.com/",
        };

        new DestinationContractValidator().TestValidate(destination)
            .ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-uri")]
    [InlineData("ftp://orders-a.example.com/")]
    public void Address_ShouldRejectNonAbsoluteHttpUri(string address)
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = address,
        };

        new DestinationContractValidator().TestValidate(destination)
            .ShouldHaveValidationErrorFor(x => x.Address);
    }

    [Theory]
    [InlineData("health")]
    [InlineData("ftp://orders-a.example.com/health")]
    public void Health_ShouldRejectNonAbsoluteHttpUri(string health)
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.example.com/",
            Health = health,
        };

        new DestinationContractValidator().TestValidate(destination)
            .ShouldHaveValidationErrorFor(x => x.Health);
    }
}
