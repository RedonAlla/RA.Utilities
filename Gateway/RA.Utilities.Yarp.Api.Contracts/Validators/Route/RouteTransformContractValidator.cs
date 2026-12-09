using FluentValidation;
using RA.Utilities.Yarp.Api.Contracts.Route;

namespace RA.Utilities.Yarp.Api.Contracts.Validators.Route;

internal sealed class RouteTransformContractValidator : AbstractValidator<RouteTransformContract>
{
    public RouteTransformContractValidator()
    {
        RuleFor(x => x.Position)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Position must be zero or greater.");

        RuleFor(x => x.Key)
            .NotEmpty()
            .WithMessage("Key is required.");

        RuleFor(x => x.Value)
            .NotNull()
            .WithMessage("Value is required.");
    }
}
