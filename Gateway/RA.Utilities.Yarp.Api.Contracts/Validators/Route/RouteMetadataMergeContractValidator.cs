using System;
using System.Linq;
using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteMetadataMergeContractValidator : AbstractValidator<RouteMetadataMergeContract>
{
    public RouteMetadataMergeContractValidator()
    {
        RuleFor(contract => contract.Entries)
            .NotNull()
            .WithMessage("Metadata entries are required.");

        RuleFor(contract => contract.Entries)
            .Must(HaveUniqueKeys)
            .When(contract => contract.Entries is not null)
            .WithMessage("Metadata keys must be unique (case-sensitive).");

        RuleForEach(contract => contract.Entries)
            .SetValidator(new RouteMetadataEntryContractValidator());
    }

    private static bool HaveUniqueKeys(RouteMetadataEntryContract[] entries) =>
        entries.All(entry => entry is not null) &&
        entries
            .Select(entry => entry.Key)
            .Distinct(StringComparer.Ordinal)
            .Count() == entries.Length;
}
