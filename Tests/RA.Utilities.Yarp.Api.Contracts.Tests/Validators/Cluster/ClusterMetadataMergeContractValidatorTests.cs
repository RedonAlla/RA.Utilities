using FluentValidation.TestHelper;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Tests.Validators.Cluster;

/// <summary>
/// Tests for <see cref="ClusterMetadataMergeContractValidator"/>.
/// </summary>
public sealed class ClusterMetadataMergeContractValidatorTests
{
    [Fact]
    public void UniqueKeys_ShouldPass()
    {
        ClusterMetadataMergeContract contract = Contract(
            new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
            new ClusterMetadataEntryContract { Key = "tier", Value = "gold" });

        new ClusterMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DuplicateKeys_ShouldFail()
    {
        ClusterMetadataMergeContract contract = Contract(
            new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
            new ClusterMetadataEntryContract { Key = "team", Value = "billing" });

        TestValidationResult<ClusterMetadataMergeContract> result =
            new ClusterMetadataMergeContractValidator().TestValidate(contract);

        result.ShouldHaveValidationErrorFor(contract => contract.Entries)
            .WithErrorMessage("Metadata keys must be unique (case-sensitive).");
    }

    [Fact]
    public void CaseDifferingKeys_ShouldPass()
    {
        ClusterMetadataMergeContract contract = Contract(
            new ClusterMetadataEntryContract { Key = "team", Value = "checkout" },
            new ClusterMetadataEntryContract { Key = "TEAM", Value = "billing" });

        new ClusterMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void InvalidEntries_ShouldFail()
    {
        ClusterMetadataMergeContract contract = Contract(
            new ClusterMetadataEntryContract { Key = "", Value = "checkout" },
            new ClusterMetadataEntryContract { Key = "tier", Value = null! });

        TestValidationResult<ClusterMetadataMergeContract> result =
            new ClusterMetadataMergeContractValidator().TestValidate(contract);

        result.ShouldHaveValidationErrorFor("Entries[0].Key");
        result.ShouldHaveValidationErrorFor("Entries[1].Value");
    }

    [Fact]
    public void MissingEntries_ShouldFail()
    {
        var contract = new ClusterMetadataMergeContract { Entries = null! };

        new ClusterMetadataMergeContractValidator()
            .TestValidate(contract)
            .ShouldHaveValidationErrorFor(contract => contract.Entries)
            .WithErrorMessage("Metadata entries are required.");
    }

    private static ClusterMetadataMergeContract Contract(params ClusterMetadataEntryContract[] entries) =>
        new() { Entries = entries };
}
