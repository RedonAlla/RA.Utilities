using System;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class ClusterMetadataMergeContractValidator : AbstractValidator<ClusterMetadataMergeContract>
{
    public ClusterMetadataMergeContractValidator()
    {
        RuleFor(contract => contract.Entries)
            .NotNull()
            .WithMessage("Metadata entries are required.");

        RuleFor(contract => contract.Entries)
            .Must(HaveUniqueKeys)
            .When(contract => contract.Entries is not null)
            .WithMessage("Metadata keys must be unique (case-sensitive).");

        RuleForEach(contract => contract.Entries)
            .SetValidator(new ClusterMetadataEntryContractValidator());
    }

    private static bool HaveUniqueKeys(ClusterMetadataEntryContract[] entries) =>
        entries.All(entry => entry is not null) &&
        entries
            .Select(entry => entry.Key)
            .Distinct(StringComparer.Ordinal)
            .Count() == entries.Length;
}
