using FluentAssertions;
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

    [Fact]
    public void Address_ShouldRejectShorterThanMinimumLength()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "abcd",
        };

        new DestinationContractValidator().TestValidate(destination)
            .ShouldHaveValidationErrorFor(x => x.Address)
            .WithErrorMessage("Address must be at least 5 characters long.");
    }

    [Fact]
    public void ValidMetadata_ShouldPass()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.example.com/",
            Metadata = new Dictionary<string, string> { ["region"] = "eu-west" },
        };

        new DestinationContractValidator().TestValidate(destination)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void InvalidMetadata_ShouldFail()
    {
        var destination = new DestinationBaseContract
        {
            Name = "orders-a",
            Address = "https://orders-a.example.com/",
            Metadata = new Dictionary<string, string>
            {
                [""] = "value",
                ["owner"] = null!,
            },
        };

        TestValidationResult<DestinationBaseContract> result =
            new DestinationContractValidator().TestValidate(destination);

        result.ShouldHaveValidationErrorFor(x => x.Metadata)
            .WithErrorMessage("Metadata keys must not be empty or whitespace.");
        result.Errors.Should().Contain(error =>
            error.ErrorMessage.Contains("Metadata value for key 'owner' must not be null."));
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
