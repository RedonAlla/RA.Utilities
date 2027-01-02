using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Cluster;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal sealed class ClusterMetadataEntryContractValidator : AbstractValidator<ClusterMetadataEntryContract>
{
    public ClusterMetadataEntryContractValidator()
    {
        RuleFor(entry => entry.Key)
            .NotEmpty()
            .WithMessage("Metadata keys must not be empty or whitespace.");

        RuleFor(entry => entry.Value)
            .NotNull()
            .WithMessage(entry => $"Metadata value for key '{entry.Key}' must not be null.");
    }
}
