using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteMetadataEntryContractValidator"/>.
/// </summary>
public sealed class RouteMetadataEntryContractValidatorTests
{
    [Fact]
    public void ValidEntry_ShouldPass()
    {
        var entry = new RouteMetadataEntryContract { Key = "team", Value = "checkout" };

        new RouteMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Key_ShouldNotBeEmptyOrWhitespace(string key)
    {
        var entry = new RouteMetadataEntryContract { Key = key, Value = "checkout" };

        new RouteMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldHaveValidationErrorFor(entry => entry.Key)
            .WithErrorMessage("Metadata keys must not be empty or whitespace.");
    }

    [Fact]
    public void Value_ShouldNotBeNull()
    {
        var entry = new RouteMetadataEntryContract { Key = "team", Value = null! };

        new RouteMetadataEntryContractValidator()
            .TestValidate(entry)
            .ShouldHaveValidationErrorFor(entry => entry.Value)
            .WithErrorMessage("Metadata value for key 'team' must not be null.");
    }
}
