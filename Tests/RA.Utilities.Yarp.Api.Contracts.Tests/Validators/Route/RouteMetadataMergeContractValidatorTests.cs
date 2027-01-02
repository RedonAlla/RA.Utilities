using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.Api.Contracts.Validators.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Route;

/// <summary>
/// Tests for <see cref="RouteMetadataMergeContractValidator"/>.
/// </summary>
public sealed class RouteMetadataMergeContractValidatorTests
{
    [Fact]
    public void UniqueKeys_ShouldPass()
    {
        RouteMetadataMergeContract contract = Contract(
            new RouteMetadataEntryContract { Key = "team", Value = "checkout" },
            new RouteMetadataEntryContract { Key = "tier", Value = "gold" });

        new RouteMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicateKeys_ShouldFail()
    {
        RouteMetadataMergeContract contract = Contract(
            new RouteMetadataEntryContract { Key = "team", Value = "checkout" },
            new RouteMetadataEntryContract { Key = "team", Value = "billing" });

        TestValidationResult<RouteMetadataMergeContract> result =
            new RouteMetadataMergeContractValidator().TestValidate(contract);

        result.ShouldHaveValidationErrorFor(contract => contract.Entries)
            .WithErrorMessage("Metadata keys must be unique (case-sensitive).");
    }

    [Fact]
    public void CaseDifferingKeys_ShouldPass()
    {
        RouteMetadataMergeContract contract = Contract(
            new RouteMetadataEntryContract { Key = "team", Value = "checkout" },
            new RouteMetadataEntryContract { Key = "TEAM", Value = "billing" });

        new RouteMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void InvalidEntries_ShouldFail()
    {
        RouteMetadataMergeContract contract = Contract(
            new RouteMetadataEntryContract { Key = "", Value = "checkout" },
            new RouteMetadataEntryContract { Key = "tier", Value = null! });

        TestValidationResult<RouteMetadataMergeContract> result =
            new RouteMetadataMergeContractValidator().TestValidate(contract);

        result.ShouldHaveValidationErrorFor("Entries[0].Key");
        result.ShouldHaveValidationErrorFor("Entries[1].Value");
    }

    [Fact]
    public void MissingEntries_ShouldFail()
    {
        var contract = new RouteMetadataMergeContract { Entries = null! };

        new RouteMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(contract => contract.Entries)
            .WithErrorMessage("Metadata entries are required.");
    }

    private static RouteMetadataMergeContract Contract(params RouteMetadataEntryContract[] entries) =>
        new() { Entries = entries };
}
