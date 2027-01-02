using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="ClusterMetadataEntryContractValidator"/>.
/// </summary>
public sealed class ClusterMetadataEntryContractValidatorTests
{
    [Fact]
    public void ValidEntry_ShouldPass()
    {
        var entry = new ClusterMetadataEntryContract { Key = "team", Value = "checkout" };

        new ClusterMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Key_ShouldNotBeEmptyOrWhitespace(string key)
    {
        var entry = new ClusterMetadataEntryContract { Key = key, Value = "checkout" };

        new ClusterMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldHaveValidationErrorFor(entry => entry.Key)
            .WithErrorMessage("Metadata keys must not be empty or whitespace.");
    }

    [Fact]
    public void Value_ShouldNotBeNull()
    {
        var entry = new ClusterMetadataEntryContract { Key = "team", Value = null! };

        new ClusterMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldHaveValidationErrorFor(entry => entry.Value)
            .WithErrorMessage("Metadata value for key 'team' must not be null.");
    }
}
