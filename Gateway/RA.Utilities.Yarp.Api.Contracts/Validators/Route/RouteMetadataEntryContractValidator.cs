using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteMetadataEntryContractValidator : AbstractValidator<RouteMetadataEntryContract>
{
    public RouteMetadataEntryContractValidator()
    {
        RuleFor(entry => entry.Key)
            .NotEmpty()
            .WithMessage("Metadata keys must not be empty or whitespace.");

        RuleFor(entry => entry.Value)
            .NotNull()
            .WithMessage(entry => $"Metadata value for key '{entry.Key}' must not be null.");
    }
}
