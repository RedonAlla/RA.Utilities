using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Base;
using RA.Utilities.Yarp.Api.Contracts.Constants;
using RA.Utilities.Yarp.Api.Contracts.Validators.Common;
using RA.Utilities.Yarp.Api.Contracts.Validators.Extensions;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Cluster;

internal class DestinationContractValidator : AbstractValidator<DestinationBaseContract>
{
    public DestinationContractValidator()
    {
        RuleFor(d => d.Name)
            .NotEmpty()
            .WithMessage("Destination Name it is required");

        RuleFor(d => d.Address)
            .NotEmpty()
            .WithMessage("Address is required.")
            .MinimumLength(DestinationConstants.AddressMinLength)
            .WithMessage($"Address must be at least {DestinationConstants.AddressMinLength} characters long.")
            .MaximumLength(DestinationConstants.AddressMaxLength)
            .WithMessage($"Address must be at most {DestinationConstants.AddressMaxLength} characters long.")
            .Must(UriConstraints.IsAbsoluteHttpUri)
            .WithMessage("Address must be an absolute http(s) URI.");

        When(d => !string.IsNullOrWhiteSpace(d.Health), () =>
            RuleFor(d => d.Health)
                .MaximumLength(DestinationConstants.HostMaxLength)
                .WithMessage($"Health must be at most {DestinationConstants.HostMaxLength} characters long.")
                .Must(UriConstraints.IsAbsoluteHttpUri)
                .WithMessage("Health must be an absolute http(s) URI.")
        );

        When(d => !string.IsNullOrWhiteSpace(d.Host), () =>
            RuleFor(d => d.Host)
                .MaximumLength(DestinationConstants.HostMaxLength)
                .WithMessage($"Host must be at most {DestinationConstants.HostMaxLength} characters long.")
                .Must(HostHeaderConstraints.IsHostHeader)
                .WithMessage("Host must be a host name with an optional port.")
        );

        RuleFor(d => d.Metadata)
            .MustBeValidMetadata();
    }
}
